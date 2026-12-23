#pragma warning disable CS1591

using HarmonyLib;
using MBMScripts;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Xml.Linq;
using SystemExtensionLib.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SystemExtensionLib.Systems;

public class ExtendedHotKeySystem
{
    internal static void Initialize()
    {
        AddHotKeyToOPTION();
    }
    private static void AddHotKeyToOPTION()
    {
        var root = GameObject.Find("Title/Canvas Menu");

        var optionsList = root.transform.Find("LetterBox/Frame/OPTIONS List").transform;

        var referenceOption = optionsList.Find("Sound").gameObject;
        int soundIndex = referenceOption.transform.GetSiblingIndex();

        referenceOption.SetActive(false);
        var hotKeyOption = GameObject.Instantiate(referenceOption, optionsList);
        hotKeyOption.name = "HotKeyButton";
        hotKeyOption.transform.SetSiblingIndex(soundIndex + 1);
        referenceOption.SetActive(true);

        var interactionWindow = hotKeyOption.GetComponent<InteractionWindow>();
        Traverse.Create(interactionWindow).Field("m_GameWindow").SetValue(EGameWindow.MenuHotKey);

        var referenceFormattingText = hotKeyOption.transform.GetComponentInChildren<ReferenceFormattingText>();
        referenceFormattingText.Value = "HOTKEY";

        hotKeyOption.SetActive(true);
    }
}
