using System;
using System.Collections.Generic;
using UnityEngine;

namespace Monet5379
{
    public static class DeveloperGuiCatalog
    {
        private static readonly List<IDeveloperGuiPanel> _panels = new();
        private static string[] _titles = Array.Empty<string>();

        public static IReadOnlyList<IDeveloperGuiPanel> Panels => _panels;

        public static string[] Titles => _titles;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetForDomainReload()
        {
            _panels.Clear();
            _titles = Array.Empty<string>();
        }

        public static void Register(IDeveloperGuiPanel panel)
        {
            if (panel == null)
            {
                return;
            }

            Type type = panel.GetType();
            for (int i = 0; i < _panels.Count; i++)
            {
                if (_panels[i].GetType() == type)
                {
                    return;
                }
            }

            int order = panel.Order;
            int insertIndex = _panels.Count;
            for (int i = 0; i < _panels.Count; i++)
            {
                if (_panels[i].Order > order)
                {
                    insertIndex = i;
                    break;
                }
            }

            _panels.Insert(insertIndex, panel);
            RebuildTitles();
        }

        private static void RebuildTitles()
        {
            _titles = new string[_panels.Count];
            for (int i = 0; i < _panels.Count; i++)
            {
                _titles[i] = _panels[i].Title;
            }
        }
    }
}
