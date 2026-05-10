// SPDX-FileCopyrightText: 2025 Your_Name
// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Client.UserInterface.Fragments;
using Content.Shared.CartridgeLoader;
using Content.Shared.CartridgeLoader.Cartridges;
using Robust.Client.UserInterface;

namespace Content.Client.CartridgeLoader.Cartridges;

public sealed partial class AtmosphericAlertsUiFragment : UIFragment
{
    private AtmosphericAlertsCartridgeUI? _ui;

    public override Control GetUIFragmentRoot()
    {
        return _ui!;
    }

    public override void Setup(BoundUserInterface userInterface, EntityUid? fragmentOwner)
    {
        _ui = new AtmosphericAlertsCartridgeUI();
        _ui.Setup(fragmentOwner);
    }

    public override void UpdateState(BoundUserInterfaceState state)
    {
        if (state is not AtmosphericAlertsCartridgeState cartridgeState)
            return;

        _ui?.UpdateState(cartridgeState);
    }
}
