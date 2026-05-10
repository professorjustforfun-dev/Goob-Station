// SPDX-FileCopyrightText: 2025 Your_Name
// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Server.Atmos.Monitor.Components;
using Content.Server.Atmos.Monitor.Systems;
using Content.Server.Power.Components;
using Content.Shared.Atmos;
using Content.Shared.Atmos.Components;
using Content.Shared.Atmos.Consoles;
using Content.Shared.Atmos.Monitor;
using Content.Shared.DeviceNetwork.Components;
using Content.Shared.CartridgeLoader;
using Content.Shared.CartridgeLoader.Cartridges;
using Robust.Server.GameObjects;
using Robust.Shared.Network;
using System.Collections.Generic;

namespace Content.Server.CartridgeLoader.Cartridges;

public sealed class AtmosphericAlertsCartridgeSystem : EntitySystem
{
    [Dependency] private readonly CartridgeLoaderSystem _cartridgeLoaderSystem = default!;
    [Dependency] private readonly AtmosAlertsComputerSystem _atmosAlertsSystem = default!;
    [Dependency] private readonly UserInterfaceSystem _uiSystem = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<AtmosphericAlertsCartridgeComponent, CartridgeAddedEvent>(OnCartridgeAdded);
        SubscribeLocalEvent<AtmosphericAlertsCartridgeComponent, CartridgeRemovedEvent>(OnCartridgeRemoved);
        SubscribeLocalEvent<AtmosphericAlertsCartridgeComponent, CartridgeUiReadyEvent>(OnUiReady);
    }

    private void OnCartridgeAdded(Entity<AtmosphericAlertsCartridgeComponent> ent, ref CartridgeAddedEvent args)
    {
        // Cartridge added
        UpdateUserInterface(ent, args.Loader);
    }

    private void OnCartridgeRemoved(Entity<AtmosphericAlertsCartridgeComponent> ent, ref CartridgeRemovedEvent args)
    {
        // only cleanup when the program itself is removed
        if (!_cartridgeLoaderSystem.HasProgram<AtmosphericAlertsCartridgeComponent>(args.Loader))
        {
            // Cleanup if needed
        }
    }

    private void OnUiReady(Entity<AtmosphericAlertsCartridgeComponent> ent, ref CartridgeUiReadyEvent args)
    {
        UpdateUserInterface(ent, args.Loader);
    }

    private void UpdateUserInterface(Entity<AtmosphericAlertsCartridgeComponent> cartridge, EntityUid loader)
    {
        // Collect all air and fire alarms from all grids
        var airAlarms = new List<AtmosAlertsComputerEntry>();
        var fireAlarms = new List<AtmosAlertsComputerEntry>();

        // Query all atmos alert devices
        var query = AllEntityQuery<AtmosAlertsDeviceComponent, AtmosAlarmableComponent, DeviceNetworkComponent, TransformComponent>();
        while (query.MoveNext(out var ent, out var device, out var alarmable, out var network, out var xform))
        {
            if (!xform.Anchored)
                continue;

            // If emagged, change the alarm type to normal
            var alarmState = (alarmable.LastAlarmState == AtmosAlarmType.Emagged) ? AtmosAlarmType.Normal : alarmable.LastAlarmState;

            // Unpowered alarms can't sound
            if (TryComp<ApcPowerReceiverComponent>(ent, out var power) && !power.Powered)
                alarmState = AtmosAlarmType.Invalid;

            // Create entry
            var netEnt = GetNetEntity(ent);
            var entry = new AtmosAlertsComputerEntry
            (
                netEnt,
                GetNetCoordinates(xform.Coordinates),
                device.Group,
                alarmState,
                MetaData(ent).EntityName,
                network.Address
            );

            // Add to appropriate list
            if (device.Group == AtmosAlertsComputerGroup.AirAlarm)
                airAlarms.Add(entry);
            else if (device.Group == AtmosAlertsComputerGroup.FireAlarm)
                fireAlarms.Add(entry);
        }

        // Resolve the map entity from the loader's current location.
        EntityUid? mapEntity = null;
        if (TryComp<TransformComponent>(loader, out var loaderXform))
        {
            mapEntity = loaderXform.GridUid ?? loaderXform.MapUid;

            var currentParent = loaderXform.ParentUid;
            while (mapEntity == null && currentParent != EntityUid.Invalid)
            {
                if (!TryComp<TransformComponent>(currentParent, out var parentXform))
                    break;

                mapEntity = parentXform.GridUid ?? parentXform.MapUid;
                currentParent = parentXform.ParentUid;
            }
        }

        // Get station name from the resolved map entity if possible.
        var stationName = "Unknown";
        if (mapEntity != null && TryComp<MetaDataComponent>(mapEntity.Value, out var stationMetaData))
        {
            stationName = stationMetaData.EntityName;
        }
        else if (TryComp<MetaDataComponent>(loader, out var metadata))
        {
            stationName = metadata.EntityName;
        }

        // Create state
        var state = new AtmosphericAlertsCartridgeState(
            airAlarms.ToArray(),
            fireAlarms.ToArray(),
            mapEntity == null ? null : GetNetEntity(mapEntity.Value),
            stationName);

        // Send state to UI via CartridgeLoader UiKey
        if (TryComp<CartridgeLoaderComponent>(loader, out var loaderComp))
        {
            _uiSystem.SetUiState(loader, loaderComp.UiKey, state);
        }
    }
}

