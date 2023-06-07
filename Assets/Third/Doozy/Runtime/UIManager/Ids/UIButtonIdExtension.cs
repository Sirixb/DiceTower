// Copyright (c) 2015 - 2022 Doozy Entertainment. All Rights Reserved.
// This code can only be used under the standard Unity Asset Store End User License Agreement
// A Copy of the EULA APPENDIX 1 is available at http://unity3d.com/company/legal/as_terms

//.........................
//.....Generated Class.....
//.........................
//.......Do not edit.......
//.........................

using System.Collections.Generic;
// ReSharper disable All
namespace Doozy.Runtime.UIManager.Components
{
    public partial class UIButton
    {
        public static IEnumerable<UIButton> GetButtons(UIButtonId.Battle id) => GetButtons(nameof(UIButtonId.Battle), id.ToString());
        public static bool SelectButton(UIButtonId.Battle id) => SelectButton(nameof(UIButtonId.Battle), id.ToString());
    }
}

namespace Doozy.Runtime.UIManager
{
    public partial class UIButtonId
    {
        public enum Battle
        {
            GoToGameplay,
            GoToTowerMap,
            GoToTowerPicked,
            GoToTowerSelection
        }    
    }
}