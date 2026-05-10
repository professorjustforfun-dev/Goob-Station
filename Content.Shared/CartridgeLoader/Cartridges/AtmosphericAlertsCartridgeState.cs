// SPDX-FileCopyrightText: 2025 Your_Name
// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.Atmos.Components;
using Content.Shared.CartridgeLoader;
using Robust.Shared.Network;
using Robust.Shared.Serialization;

namespace Content.Shared.CartridgeLoader.Cartridges;

[Serializable, NetSerializable]
public sealed class AtmosphericAlertsCartridgeState : BoundUserInterfaceState
{
    public AtmosAlertsComputerEntry[] AirAlarms;
    public AtmosAlertsComputerEntry[] FireAlarms;
    public NetEntity? MapNetEntity;
    public string StationName;

    public AtmosphericAlertsCartridgeState(
        AtmosAlertsComputerEntry[] airAlarms,
        AtmosAlertsComputerEntry[] fireAlarms,
        NetEntity? mapNetEntity,
        string stationName)
    {
        AirAlarms = airAlarms;
        FireAlarms = fireAlarms;
        MapNetEntity = mapNetEntity;
        StationName = stationName;
    }
}
