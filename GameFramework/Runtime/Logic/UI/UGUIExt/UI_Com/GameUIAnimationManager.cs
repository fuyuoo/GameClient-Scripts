// Copyright (c) 2015 - 2016 Doozy Entertainment / Marlink Trading SRL. All Rights Reserved.
// This code can only be used under the standard Unity Asset Store End User License Agreement
// A Copy of the EULA APPENDIX 1 is available at http://unity3d.com/company/legal/as_terms

using UnityEngine;

namespace GameFramework.Logic
{
    [System.Serializable]
    [DisallowMultipleComponent]
    public class GameUIAnimationManager
    {
        private static GameUIAnimationManager m_inst;
        private static readonly object m_lock = new object();
        
        public static GameUIAnimationManager Inst
        {
            get
            {
                if (m_inst == null)
                {
                    lock (m_lock)
                    {
                        if (m_inst == null)
                        {
                            m_inst = new GameUIAnimationManager();
                        }
                    }
                }
                return m_inst;
            }
        }

        //    #region Enums - AnimationType, ButtonLoopType
        //    public enum AnimationType
        //    {
        //        IN,
        //        LOOP,
        //        OUT,
        //        OnClick,
        //        ButtonLoops
        //    }

        //    public enum ButtonLoopType
        //    {
        //        None,
        //        Normal,
        //        Highlighted
        //    }
        //    #endregion

        //    #region Internal Classes --> InAnimations, LoopAnimations, OutAnimations, OnClickAnimations, ButtonLoopsAnimations
        //    [System.Serializable]
        //    public class InAnimations
        //    {
        //        public string inAnimationsPresetName = DEFAULT_PRESET_NAME;
        //        public UIAnimator.MoveIn moveIn;
        //        public UIAnimator.RotationIn rotationIn;
        //        public UIAnimator.ScaleIn scaleIn;
        //        public UIAnimator.FadeIn fadeIn;
        //    }

        //    [System.Serializable]
        //    public class LoopAnimations
        //    {
        //        public string loopAnimationsPresetName = DEFAULT_PRESET_NAME;
        //        public UIAnimator.MoveLoop moveLoop;
        //        public UIAnimator.RotationLoop rotationLoop;
        //        public UIAnimator.ScaleLoop scaleLoop;
        //        public UIAnimator.FadeLoop fadeLoop;
        //    }

        //    [System.Serializable]
        //    public class OutAnimations
        //    {
        //        public string outAnimationsPresetName = DEFAULT_PRESET_NAME;
        //        public UIAnimator.MoveOut moveOut;
        //        public UIAnimator.RotationOut rotationOut;
        //        public UIAnimator.ScaleOut scaleOut;
        //        public UIAnimator.FadeOut fadeOut;
        //    }

        [System.Serializable]
        public class OnClickAnimations
        {
            #region Punch Position                                          
            //Punches a RectTransform's anchoredPosition towards the given direction and then back to the starting one as if it was connected to the starting position via an elastic.
            public bool punchPositionEnabled = false;
            public Vector2 punchPositionPunch = new Vector2(0, 20);          //The direction and strength of the punch (added to the Transform's current position)
            public bool punchPositionSnapping = false;                      //If TRUE the tween will smoothly snap all values to integers
            public float punchPositionDuration = 0.2f;                      //The duration of the tween
            public int punchPositionVibrato = 4;                            //Indicates how much will the punch vibrate
            public float punchPositionElasticity = 0.5f;                    //Represents how much (0 to 1) the vector will go beyond the starting position when bouncing backwards. 1 creates a full oscillation between the punch direction and the opposite direction, while 0 oscillates only between the punch and the start position
            public float punchPositionDelay = 0f;                           //Start delay for the tween
            #endregion

            #region Punch Rotation
            //Punches a Transform's localRotation towards the given size and then back to the starting one as if it was connected to the starting rotation via an elastic.
            public bool punchRotationEnabled = false;
            public Vector3 punchRotationPunch = new Vector3(0, 0, 30);        //The punch strength (added to the Transform's current rotation)
            public float punchRotationDuration = 0.2f;                      //The duration of the tween
            public int punchRotationVibrato = 4;                            //Indicates how much will the punch vibrate
            public float punchRotationElasticity = 0.5f;                    //Represents how much (0 to 1) the vector will go beyond the starting rotation when bouncing backwards. 1 creates a full oscillation between the punch rotation and the opposite rotation, while 0 oscillates only between the punch and the start rotation
            public float punchRotationDelay = 0f;                           //Start delay for the tween
            #endregion

            #region Punch Scale
            //Punches a Transform's localScale towards the given size and then back to the starting one as if it was connected to the starting scale via an elastic.
            public bool punchScaleEnabled = false;
            public Vector3 punchScalePunch = new Vector3(0.2f, 0.2f, 0);    //The punch strength (added to the Transform's current scale)
            public float punchScaleDuration = 0.2f;                         //The duration of the tween
            public int punchScaleVibrato = 4;                               //Indicates how much will the punch vibrate
            public float punchScaleElasticity = 0.5f;                       //Represents how much (0 to 1) the vector will go beyond the starting size when bouncing backwards. 1 creates a full oscillation between the punch scale and the opposite scale, while 0 oscillates only between the punch scale and the start scale
            public float punchScaleDelay = 0f;                              //Start delay for the tween
            #endregion

        }

        [System.Serializable]
        public class ButtonLoopsAnimations
        {
            public bool isNormal = false;
            public GameUIAnimator.MoveLoop moveLoop = new GameUIAnimator.MoveLoop();
            public GameUIAnimator.RotationLoop rotationLoop = new GameUIAnimator.RotationLoop();
            public GameUIAnimator.ScaleLoop scaleLoop = new GameUIAnimator.ScaleLoop();
            public GameUIAnimator.FadeLoop fadeLoop = new GameUIAnimator.FadeLoop();
            public ButtonLoopsAnimations(bool _isNormal)
            {
                isNormal = _isNormal;
            }
        }


        //    #region Private Variables
        //    private UIElement uiElement = null;
        //    private UIButton uiButton = null;

        //    //Save and Load Settings
        //    private string uiAnimationsFolderPath = string.Empty;
        //    private string fileNameExtension = ".xml";
        //    #endregion

        //    #region Properties
        //    public UIElement GetUIElement
        //    {
        //        get
        //        {
        //            if (uiElement == null)
        //            {
        //                uiElement = GetComponent<UIElement>();
        //            }
        //            return uiElement;
        //        }
        //    }

        //    public UIButton GetUIButton
        //    {
        //        get
        //        {
        //            if (uiButton == null)
        //            {
        //                uiButton = GetComponent<UIButton>();
        //            }
        //            return uiButton;
        //        }
        //    }

        //    private string GetUIAnimationsFolderPath
        //    {
        //        get
        //        {
        //            if (string.IsNullOrEmpty(uiAnimationsFolderPath))
        //            {
        //                uiAnimationsFolderPath = FileHelper.GetFolderPath("DoozyUI") + "/Presets/UIAnimations/";
        //            }
        //            return uiAnimationsFolderPath;
        //        }
        //    }
        //    #endregion

        //    #region Save Preset
        //    public void SavePreset(string presetName, AnimationType animationType, ButtonLoopType buttonLoopType = ButtonLoopType.None)
        //    {
        //        if (presetName.Equals(DEFAULT_PRESET_NAME))
        //        {
        //            GameLog.Info("[DoozyUI] You cannot save a preset with the name '" + DEFAULT_PRESET_NAME + "'.");
        //            //return;
        //        }

        //        if (string.IsNullOrEmpty(presetName))
        //        {
        //            GameLog.Info("[DoozyUI] You cannot save a preset with no name.");
        //            return;
        //        }

        //        string adjustedFolderPath = GetUIAnimationsFolderPath + animationType.ToString();
        //        string presetFileName = presetName + "_" + animationType.ToString() + fileNameExtension;
        //        string filePath = adjustedFolderPath + "/" + presetFileName;

        //        switch (animationType)
        //        {
        //            case AnimationType.IN:
        //                InAnimations inAnimations = new InAnimations();
        //                inAnimations = GetUIElement.GetInAnimations;
        //                inAnimations.inAnimationsPresetName = presetName;
        //                FileHelper.writeObjectToFile(filePath, inAnimations, FileHelper.SerializeXML);
        //                //GameLog.Info("[DoozyUI] [UIElement] the '" + presetName + "' IN Animations preset has been SAVED!");
        //                break;

        //            case AnimationType.LOOP:
        //                LoopAnimations loopAnimations = new LoopAnimations();
        //                loopAnimations = GetUIElement.GetLoopAnimations;
        //                loopAnimations.loopAnimationsPresetName = presetName;
        //                FileHelper.writeObjectToFile(filePath, loopAnimations, FileHelper.SerializeXML);
        //                //GameLog.Info("[DoozyUI] [UIElement] the '" + presetName + "' LOOP Animations preset has been SAVED!");
        //                break;

        //            case AnimationType.OUT:
        //                OutAnimations outAnimations = new OutAnimations();
        //                outAnimations = GetUIElement.GetOutAnimations;
        //                outAnimations.outAnimationsPresetName = presetName;
        //                FileHelper.writeObjectToFile(filePath, outAnimations, FileHelper.SerializeXML);
        //                //GameLog.Info("[DoozyUI] [UIElement] the '" + presetName + "' OUT Animations preset has been SAVED!");
        //                break;

        //            case AnimationType.OnClick:
        //                OnClickAnimations onClickAnimationSettings = new OnClickAnimations();
        //                onClickAnimationSettings = GetUIButton.onClickAnimationSettings;
        //                onClickAnimationSettings.onClickAnimationsPresetName = presetName;
        //                FileHelper.writeObjectToFile(filePath, onClickAnimationSettings, FileHelper.SerializeXML);
        //                //GameLog.Info("[DoozyUI] [UIButton] the '" + presetName + "' OnClick Animations preset has been SAVED!");
        //                break;

        //            case AnimationType.ButtonLoops:
        //                switch (buttonLoopType)
        //                {
        //                    case ButtonLoopType.Normal:
        //                        ButtonLoopsAnimations normalAnimationSettings = new ButtonLoopsAnimations();
        //                        normalAnimationSettings = GetUIButton.normalAnimationSettings;
        //                        normalAnimationSettings.animationsPresetName = presetName;
        //                        FileHelper.writeObjectToFile(filePath, normalAnimationSettings, FileHelper.SerializeXML);
        //                        //GameLog.Info("[DoozyUI] [UIButton] the '" + presetName + "' Normal Animations preset has been SAVED!");
        //                        break;

        //                    case ButtonLoopType.Highlighted:
        //                        ButtonLoopsAnimations highlightedAnimationSettings = new ButtonLoopsAnimations();
        //                        highlightedAnimationSettings = GetUIButton.highlightedAnimationSettings;
        //                        highlightedAnimationSettings.animationsPresetName = presetName;
        //                        FileHelper.writeObjectToFile(filePath, highlightedAnimationSettings, FileHelper.SerializeXML);
        //                        //GameLog.Info("[DoozyUI] [UIButton] the '" + presetName + "' Highlighted Animations preset has been SAVED!");
        //                        break;

        //                    case ButtonLoopType.None: //we should not be able to get here
        //                        GameLog.Info("[DoozyUI] [UIButton] You are trying to save a preset named '" + presetName + "'. Something went wrong and the preset was not saved. This should not happen.");
        //                        break;

        //                    default:
        //                        GameLog.Info("[DoozyUI] [UIButton] You are trying to save a preset named '" + presetName + "'. Something went wrong and the preset was not saved. This should not happen.");
        //                        break;
        //                }
        //                break;
        //        }

        //        LoadPresetList(animationType);
        //        LoadPreset(presetName, animationType, buttonLoopType);
        //    }
        //    #endregion

        //    #region Load Preset
        //    public void LoadPreset(string presetName, AnimationType animationType, ButtonLoopType buttonLoopType = ButtonLoopType.None)
        //    {
        //        string adjustedFolderPath = GetUIAnimationsFolderPath + animationType.ToString();
        //        string presetFileName = presetName + "_" + animationType.ToString() + fileNameExtension;
        //        string filePath = adjustedFolderPath + "/" + presetFileName;

        //        switch (animationType)
        //        {
        //            case AnimationType.IN:
        //                //UIElement.InAnimations inAnimations = new UIElement.InAnimations();
        //                GetUIElement.SetInAnimations = FileHelper.readObjectFile<InAnimations>(filePath, FileHelper.DeserializeXML<InAnimations>);
        //                for (int i = 0; i < GetUIElement.inAnimationsPresetNames.Length; i++)
        //                {
        //                    if (GetUIElement.GetInAnimations.inAnimationsPresetName.Equals(GetUIElement.inAnimationsPresetNames[i]))
        //                    {
        //                        GetUIElement.activeInAnimationsPresetIndex = i;
        //                        break;
        //                    }
        //                }
        //                //GameLog.Info("[DoozyUI] [UIElement] the '" + presetName + "' IN Animations preset has been LOADED!");
        //                break;

        //            case AnimationType.LOOP:
        //                //UIElement.LoopAnimations loopAnimations = new UIElement.LoopAnimations();
        //                GetUIElement.SetLoopAnimations = FileHelper.readObjectFile<LoopAnimations>(filePath, FileHelper.DeserializeXML<LoopAnimations>);
        //                for (int i = 0; i < GetUIElement.loopAnimationsPresetNames.Length; i++)
        //                {
        //                    if (GetUIElement.GetLoopAnimations.loopAnimationsPresetName.Equals(GetUIElement.loopAnimationsPresetNames[i]))
        //                    {
        //                        GetUIElement.activeLoopAnimationsPresetIndex = i;
        //                        break;
        //                    }
        //                }
        //                //GameLog.Info("[DoozyUI] [UIElement] the '" + presetName + "' LOOP Animations preset has been LOADED!");
        //                break;

        //            case AnimationType.OUT:
        //                //UIElement.OutAnimations outAnimations = new UIElement.OutAnimations();
        //                GetUIElement.SetOutAnimations = FileHelper.readObjectFile<OutAnimations>(filePath, FileHelper.DeserializeXML<OutAnimations>);
        //                for (int i = 0; i < GetUIElement.outAnimationsPresetNames.Length; i++)
        //                {
        //                    if (GetUIElement.GetOutAnimations.outAnimationsPresetName.Equals(GetUIElement.outAnimationsPresetNames[i]))
        //                    {
        //                        GetUIElement.activeOutAnimationsPresetIndex = i;
        //                        break;
        //                    }
        //                }
        //                //GameLog.Info("[DoozyUI] [UIElement] the '" + presetName + "' OUT Animations preset has been LOADED!");
        //                break;

        //            case AnimationType.OnClick:
        //                GetUIButton.onClickAnimationSettings = FileHelper.readObjectFile<OnClickAnimations>(filePath, FileHelper.DeserializeXML<OnClickAnimations>);
        //                GetUIButton.onClickAnimationsPresetName = presetName;
        //                for (int i = 0; i < GetUIButton.onClickAnimationsPresetNames.Length; i++)
        //                {
        //                    if (GetUIButton.onClickAnimationsPresetName.Equals(GetUIButton.onClickAnimationsPresetNames[i]))
        //                    {
        //                        GetUIButton.activeOnclickAnimationsPresetIndex = i;
        //                        break;
        //                    }
        //                }
        //                //GameLog.Info("[DoozyUI] [UIButton] the '" + presetName + "' OnClick Animations preset has been LOADED!");
        //                break;

        //            case AnimationType.ButtonLoops:
        //                switch (buttonLoopType)
        //                {
        //                    case ButtonLoopType.Normal:
        //                        GetUIButton.normalAnimationSettings = FileHelper.readObjectFile<ButtonLoopsAnimations>(filePath, FileHelper.DeserializeXML<ButtonLoopsAnimations>);
        //                        GetUIButton.normalAnimationsPresetName = presetName;
        //                        for (int i = 0; i < GetUIButton.buttonLoopsAnimationsPresetNames.Length; i++)
        //                        {
        //                            if (GetUIButton.normalAnimationsPresetName.Equals(GetUIButton.buttonLoopsAnimationsPresetNames[i]))
        //                            {
        //                                GetUIButton.activeNormalAnimationsPresetIndex = i;
        //                                break;
        //                            }
        //                        }
        //                        //GameLog.Info("[DoozyUI] [UIButton] the '" + presetName + "' Normal Animations preset has been LOADED!");
        //                        break;

        //                    case ButtonLoopType.Highlighted:
        //                        GetUIButton.highlightedAnimationSettings = FileHelper.readObjectFile<ButtonLoopsAnimations>(filePath, FileHelper.DeserializeXML<ButtonLoopsAnimations>);
        //                        GetUIButton.highlightedAnimationsPresetName = presetName;
        //                        for (int i = 0; i < GetUIButton.buttonLoopsAnimationsPresetNames.Length; i++)
        //                        {
        //                            if (GetUIButton.highlightedAnimationsPresetName.Equals(GetUIButton.buttonLoopsAnimationsPresetNames[i]))
        //                            {
        //                                GetUIButton.activeHighlightedAnimationsPresetIndex = i;
        //                                break;
        //                            }
        //                        }
        //                        //GameLog.Info("[DoozyUI] [UIButton] the '" + presetName + "' Highlighted Animations preset has been LOADED!");
        //                        break;

        //                    case ButtonLoopType.None: //we should not be able to get here
        //                        GameLog.Info("[DoozyUI] [UIButton] You are trying to load a preset named '" + presetName + "'. Something went wrong and the preset was not loaded. This should not happen.");
        //                        break;

        //                    default:
        //                        GameLog.Info("[DoozyUI] [UIButton] You are trying to load a preset named '" + presetName + "'. Something went wrong and the preset was not loaded. This should not happen.");
        //                        break;
        //                }
        //                break;
        //        }
        //    }
        //    #endregion

        //    #region Load PresetList
        //    public void LoadPresetList(AnimationType animationType)
        //    {
        //        string adjustedFolderPath = GetUIAnimationsFolderPath + animationType.ToString();
        //        string[] presetFilesInfo = Directory.GetFiles(adjustedFolderPath, "*" + fileNameExtension);
        //        int fileCount = presetFilesInfo.Length;

        //        switch (animationType)
        //        {
        //            case AnimationType.IN:
        //                if (fileCount > 0)
        //                {
        //                    GetUIElement.inAnimationsPresetNames = new string[fileCount];
        //                    fileCount = 0;
        //                    for (int i = 0; i < presetFilesInfo.Length; i++)
        //                    {
        //                        GetUIElement.inAnimationsPresetNames[fileCount] = FileHelper.readObjectFile<InAnimations>(presetFilesInfo[i], FileHelper.DeserializeXML<InAnimations>).inAnimationsPresetName;
        //                        fileCount++;
        //                    }
        //                }
        //                break;

        //            case AnimationType.LOOP:
        //                if (fileCount > 0)
        //                {
        //                    GetUIElement.loopAnimationsPresetNames = new string[fileCount];
        //                    fileCount = 0;
        //                    for (int i = 0; i < presetFilesInfo.Length; i++)
        //                    {
        //                        GetUIElement.loopAnimationsPresetNames[fileCount] = FileHelper.readObjectFile<LoopAnimations>(presetFilesInfo[i], FileHelper.DeserializeXML<LoopAnimations>).loopAnimationsPresetName;
        //                        fileCount++;
        //                    }
        //                }
        //                break;

        //            case AnimationType.OUT:
        //                if (fileCount > 0)
        //                {
        //                    GetUIElement.outAnimationsPresetNames = new string[fileCount];
        //                    fileCount = 0;
        //                    for (int i = 0; i < presetFilesInfo.Length; i++)
        //                    {
        //                        GetUIElement.outAnimationsPresetNames[fileCount] = FileHelper.readObjectFile<OutAnimations>(presetFilesInfo[i], FileHelper.DeserializeXML<OutAnimations>).outAnimationsPresetName;
        //                        fileCount++;
        //                    }
        //                }
        //                break;

        //            case AnimationType.OnClick:
        //                {
        //                    if (fileCount > 0)
        //                    {
        //                        GetUIButton.onClickAnimationsPresetNames = new string[fileCount];
        //                        fileCount = 0;
        //                        for (int i = 0; i < presetFilesInfo.Length; i++)
        //                        {
        //                            GetUIButton.onClickAnimationsPresetNames[fileCount] = FileHelper.readObjectFile<OnClickAnimations>(presetFilesInfo[i], FileHelper.DeserializeXML<OnClickAnimations>).onClickAnimationsPresetName;
        //                            fileCount++;
        //                        }
        //                    }
        //                }
        //                break;

        //            case AnimationType.ButtonLoops:
        //                {
        //                    if (fileCount > 0)
        //                    {
        //                        GetUIButton.buttonLoopsAnimationsPresetNames = new string[fileCount];
        //                        fileCount = 0;
        //                        for (int i = 0; i < presetFilesInfo.Length; i++)
        //                        {
        //                            GetUIButton.buttonLoopsAnimationsPresetNames[fileCount] = FileHelper.readObjectFile<ButtonLoopsAnimations>(presetFilesInfo[i], FileHelper.DeserializeXML<ButtonLoopsAnimations>).animationsPresetName;
        //                            fileCount++;
        //                        }
        //                    }
        //                }
        //                break;
        //        }
        //    }
        //    #endregion

        //    #region Delete Preset
        //    public void DeletePreset(string presetName, AnimationType animationType, ButtonLoopType buttonLoopType = ButtonLoopType.None)
        //    {
        //        if (presetName.Equals(DEFAULT_PRESET_NAME))
        //        {
        //            GameLog.Info("[DoozyUI] You cannot (and should not) delete the default preset '" + DEFAULT_PRESET_NAME + "'.");
        //            return;
        //        }

        //        //Get the full path to the file
        //        string adjustedFolderPath = GetUIAnimationsFolderPath + animationType.ToString();
        //        string presetFileName = presetName + "_" + animationType.ToString() + fileNameExtension;
        //        string filePath = adjustedFolderPath + "/" + presetFileName;

        //        //Load the default preset settings
        //        LoadPreset(DEFAULT_PRESET_NAME, animationType, buttonLoopType);

        //        //Delete the preset file
        //        FileHelper.deleteObjectFile(filePath);

        //        //GameLog.Info("[DoozyUI] the '" + presetName + "' preset has been DELETED!");

        //        //Reload the preset list for the animation patch
        //        LoadPresetList(animationType);
        //    }
        //    #endregion
    }
}

