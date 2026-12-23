using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using ASimpleRoguelike.Inventory;
using ASimpleRoguelike.Equinox;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Audio;
using ASimpleRoguelike.Entity;
using ASimpleRoguelike.Perk;
using ASimpleRoguelike.Map;
using ASimpleRoguelike.Dialogue;

namespace ASimpleRoguelike {
    public enum SlotID {
        HEAD,
        NECK,
        CHEST,
        SHOULDER,
        UPPER_ARM,
        ELBOW,
        FOREARM,
        HAND,
        FINGER,
        BACK,
        STOMACH,
        WAIST,
        ABDOMEN,
        HIP,
        UPPER_LEG,
        KNEE,
        LOWER_LEG,
        FOOT,
        TOE
    }

    public class GlobalGameData : MonoBehaviour {
        public static ItemData item;
        public static Image spriteRenderer;

        public static bool moveMode = true;

        public static TMP_Text tooltipText;
        public static GameObject tooltip;

        public Sprite[] barrelSprites;
        public GameObject pickup;
        public Player player;
        public TimerHandler timer;
        public PhaseManager phaseManager;
        public CameraController cameraController;
        public DialogueManager dialogueManager;

        public static List<string> pauseReasons = new();

        #region Items
        public static Dictionary<SlotID, ItemData> slots = new() {
            {SlotID.HEAD, null},
            {SlotID.NECK, null},
            {SlotID.CHEST, null},
            {SlotID.SHOULDER, null},
            {SlotID.UPPER_ARM, null},
            {SlotID.ELBOW, null},
            {SlotID.FOREARM, null},
            {SlotID.HAND, null},
            {SlotID.FINGER, null},
            {SlotID.BACK, null},
            {SlotID.STOMACH, null},
            {SlotID.WAIST, null},
            {SlotID.ABDOMEN, null},
            {SlotID.HIP, null},
            {SlotID.UPPER_LEG, null},
            {SlotID.KNEE, null},
            {SlotID.LOWER_LEG, null},
            {SlotID.FOOT, null},
            {SlotID.TOE, null},
        };

        public static ItemData headSlot {get{return slots[SlotID.HEAD];} set{slots[SlotID.HEAD] = value;}}
        public static ItemData neckSlot {get{return slots[SlotID.NECK];} set{slots[SlotID.NECK] = value;}}
        public static ItemData chestSlot {get{return slots[SlotID.CHEST];} set{slots[SlotID.CHEST] = value;}}
        public static ItemData shoulderSlot {get{return slots[SlotID.SHOULDER];} set{slots[SlotID.SHOULDER] = value;}}
        public static ItemData upperArmSlot {get{return slots[SlotID.UPPER_ARM];} set{slots[SlotID.UPPER_ARM] = value;}}
        public static ItemData elbowSlot {get{return slots[SlotID.ELBOW];} set{slots[SlotID.ELBOW] = value;}}
        public static ItemData forearmSlot {get{return slots[SlotID.FOREARM];} set{slots[SlotID.FOREARM] = value;}}
        public static ItemData handSlot {get{return slots[SlotID.HAND];} set{slots[SlotID.HAND] = value;}}
        public static ItemData fingerSlot {get{return slots[SlotID.FINGER];} set{slots[SlotID.FINGER] = value;}}
        public static ItemData backSlot {get{return slots[SlotID.BACK];} set{slots[SlotID.BACK] = value;}}
        public static ItemData stomachSlot {get{return slots[SlotID.STOMACH];} set{slots[SlotID.STOMACH] = value;}}
        public static ItemData waistSlot {get{return slots[SlotID.WAIST];} set{slots[SlotID.WAIST] = value;}}
        public static ItemData abdomenSlot {get{return slots[SlotID.ABDOMEN];} set{slots[SlotID.ABDOMEN] = value;}}
        public static ItemData hipSlot {get{return slots[SlotID.HIP];} set{slots[SlotID.HIP] = value;}}
        public static ItemData upperLegSlot {get{return slots[SlotID.UPPER_LEG];} set{slots[SlotID.UPPER_LEG] = value;}}
        public static ItemData kneeSlot {get{return slots[SlotID.KNEE];} set{slots[SlotID.KNEE] = value;}}
        public static ItemData lowerLegSlot {get{return slots[SlotID.LOWER_LEG];} set{slots[SlotID.LOWER_LEG] = value;}}
        public static ItemData footSlot {get{return slots[SlotID.FOOT];} set{slots[SlotID.FOOT] = value;}}
        public static ItemData toeSlot {get{return slots[SlotID.TOE];} set{slots[SlotID.TOE] = value;}}

        public static bool HasItem(ItemData item) {
            return slots.ContainsValue(item);
        }
        #endregion

        public static GameContext gameContext = GameContext.Default;

        public static bool isPaused = false;

        public static double longestTime = 0;
        public static int highestPhase = 0;

        #region Settings
        public static AudioMixer audioMixer;
        public static List<string> audioMixerGroups = new();
        public static float[] audioMixerVolumes;
        #endregion

        #region Flags for Major Unlocks
        public static bool unlockedEquinox;
        public static bool[] unlockedEquinoxes;
        public static bool unlockedItem;
        public static bool[] unlockedItems;

        public GameObject[] backgrounds;

        public void SetBackgrounds(List<Background> backgroundsToUse) {
            for (int i = 0; i < backgrounds.Length; i++) {
                backgrounds[i].SetActive(backgroundsToUse.Contains((Background)i));
            }
        }

        public static void UnlockEquinox(GlobalGameData globalGameData, DataPrereq<EquinoxData> equinox) {
            if (!equinox.Evaluate(globalGameData)) {
                return;
            }
            int index = Equinox.Equinox.equinoxes.IndexOf(equinox.data);
            unlockedEquinoxes[index] = true;
            unlockedEquinox = true;
        }

        public static void UnlockEquinoxes(GlobalGameData globalGameData, List<DataPrereq<EquinoxData>> equinoxes) {
            foreach (DataPrereq<EquinoxData> equinox in equinoxes) {
                UnlockEquinox(globalGameData, equinox);
            }
        }

        public static void UnlockItem(GlobalGameData globalGameData, DataPrereq<ItemData> item) {
            if (!item.Evaluate(globalGameData)) {
                return;
            }
            int index = Item.items.IndexOf(item.data);
            unlockedItems[index] = true;
            unlockedItem = true;
        }

        public static void UnlockItems(GlobalGameData globalGameData, List<DataPrereq<ItemData>> items) {
            foreach (DataPrereq<ItemData> item in items) {
                UnlockItem(globalGameData, item);
            }
        }
        #endregion

        #region Factions
        public static Dictionary<string, int> factionRelations = new();
        #endregion

        #region Pause Handling
        public static void ClearPauseReasons() {
            pauseReasons.Clear();
            isPaused = false;
        }

        public static void AddPauseReason(string reason) {
            pauseReasons.Add(reason);
            isPaused = true;
        }

        public static void RemovePauseReason(string reason) {
            pauseReasons.Remove(reason);
            isPaused = pauseReasons.Count != 0;
        }
        #endregion

        public static void NewData() {
            #region Equinoxes
            unlockedEquinox = false;
            unlockedEquinoxes = new bool[Equinox.Equinox.EquinoxCount];

            for (int i = 0; i < unlockedEquinoxes.Length; i++) {
                unlockedEquinoxes[i] = false;
            }
            #endregion

            #region Items
            unlockedItem = false;
            unlockedItems = new bool[Item.ItemCount];

            for (int i = 0; i < unlockedItems.Length; i++) {
                unlockedItems[i] = false;
                //Debug.Log($"Unlocked item: {Item.items[i].name}");
            }
            #endregion

            #region Factions
            for (int i = 0; i < Faction.FactionCount - 1; i++) {
                for (int j = i + 1; j < Faction.FactionCount; j++) {
                    //Debug.Log("Setting relation between " + Faction.factions[i] + " and " + Faction.factions[j] + " to 0");
                    factionRelations[Faction.FactionNamePair(Faction.factions[i], Faction.factions[j])] = 0;
                }
            }
            #endregion
        
            #region Settings
            audioMixerVolumes = new float[audioMixerGroups.Count]; // Set all volumes to 1ss
            for (int i = 0; i < audioMixerGroups.Count; i++) {
                audioMixerVolumes[i] = 0;
            }
            #endregion

            #region Equips

            #endregion
        }

        public static void LoadData() {
            #region Equinoxes
            for (int i = 0; i < unlockedEquinoxes.Length; i++) {
                unlockedEquinoxes[i] = false;
            }
            #endregion

            #region Items
            for (int i = 0; i < unlockedItems.Length; i++) {
                unlockedItems[i] = false;
                //Debug.Log($"Locked item: {Item.items[i].name}");
            }
            #endregion

            #region Factions
            #endregion

            #region Settings

            #endregion

            #region Equips
            
            #endregion

            try {
                FileDataHandler.LoadData();
            } catch (Exception e) {
                Debug.LogError("Error loading data: " + e.Message);
                NewData();
            }
        }

        public static void SaveData() {
            try {
                FileDataHandler.SaveData();
            } catch (Exception e) {
                Debug.LogError("Error saving data: " + e.Message);
            }
        }

        /// <summary>
        /// Sets the item in the player's inventory. If the item is not null and has a sprite, the sprite is displayed.
        /// </summary>
        /// <param name="newItem">The new item to set.</param>
        public static void SetItem(ItemData newItem) {
            item = newItem;
            if (item != null && item.sprite != null) {
                spriteRenderer.sprite = item.sprite;
                spriteRenderer.gameObject.SetActive(true);
            } else {
                spriteRenderer.gameObject.SetActive(false);
            }
        }

        public List<string> dis = new();
        public List<Enemy> enemies = new();

        private void Update() {
            #if UNITY_EDITOR
            dis = pauseReasons;
            enemies = Enemy.enemies;
            #endif
        }
    }

    public static class FileDataHandler {
        private static readonly string dataDirPath = Path.Combine(Application.persistentDataPath, "Saves");
        private static readonly string dataFileName = "data.sav";  

        public static void LoadData() { 
            string fullPath = Path.Combine(dataDirPath, dataFileName);
            try {
                if (File.Exists(fullPath)) {
                    Debug.Log("Loading data from " + fullPath);
                    using FileStream stream = new(fullPath, FileMode.Open);
                    using BinaryReader reader = new(stream);

                    #region Equinoxes
                    GlobalGameData.unlockedEquinox = reader.ReadBoolean(); // Equinox Unlocked flag
                    reader.ReadArray(ref GlobalGameData.unlockedEquinoxes, Equinox.Equinox.EquinoxCount); // Unlocked Equinoxes
                    #endregion

                    #region Items
                    GlobalGameData.unlockedItem = reader.ReadBoolean(); // Item Unlocked flag
                    reader.ReadArray(ref GlobalGameData.unlockedItems, Item.ItemCount); // Unlocked Items
                    #endregion

                    GlobalGameData.longestTime = reader.ReadDouble(); // Longest Time
                    GlobalGameData.highestPhase = reader.ReadInt32(); // Highest Phase
                    GlobalGameData.gameContext = (GameContext)reader.ReadInt32(); // Game Context

                    #region Factions
                    long longer = reader.ReadInt32();
                    for (int i = 0; i < longer; i++) {
                        GlobalGameData.factionRelations[reader.ReadString()] = reader.ReadInt32();
                    }
                    #endregion

                    #region Settings
                    reader.ReadArray(ref GlobalGameData.audioMixerVolumes, GlobalGameData.audioMixerGroups.Count);
                    for (int i = 0; i < GlobalGameData.audioMixerVolumes.Length; i++) {
                        if (GlobalGameData.audioMixerVolumes[i] == 0) {
                            GlobalGameData.audioMixer.SetFloat(GlobalGameData.audioMixerGroups[i], -100);
                            continue;
                        }
                        
                        GlobalGameData.audioMixer.SetFloat(GlobalGameData.audioMixerGroups[i], Mathf.Log10(GlobalGameData.audioMixerVolumes[i]) * 20);
                    }
                    #endregion

                    #region Equips
                    /* SLOTS
                    headSlot
                    neckSlot
                    chestSlot
                    shoulderSlot
                    upperArmSlot
                    elbowSlot
                    forearmSlot
                    handSlot
                    fingerSlot
                    backSlot
                    stomachSlot
                    waistSlot
                    abdomenSlot
                    hipSlot
                    upperLegSlot
                    kneeSlot
                    lowerLegSlot
                    footSlot
                    toeSlot*/

                    foreach (SlotID I_slot in Enum.GetValues(typeof(SlotID))) {
                        GlobalGameData.slots[I_slot] = Item.items.GetSafe(reader.ReadInt32(), null);
                    }
                    
                    EquinoxHandler.currentEquinox = reader.ReadInt32();
                    #endregion
                }
            } catch (Exception e) {
                Debug.LogError("Error reading data directory: " + e.Message);
            }
        }

        public static void SaveData() {
            string fullPath = Path.Combine(dataDirPath, dataFileName);
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
                using FileStream stream = new(fullPath, FileMode.Create);
                using BinaryWriter writer = new(stream);

                #region Equinoxes
                writer.Write(GlobalGameData.unlockedEquinox); // Equinox Unlocked flag
                writer.WriteArray(GlobalGameData.unlockedEquinoxes); // Unlocked Equinoxes
                #endregion                

                #region Items
                writer.Write(GlobalGameData.unlockedItem); // Item Unlocked flag
                writer.WriteArray(GlobalGameData.unlockedItems); // Unlocked Items
                #endregion

                writer.Write(GlobalGameData.longestTime); // Longest Time
                writer.Write(GlobalGameData.highestPhase); // Highest Phase
                writer.Write((int)GlobalGameData.gameContext); // Game Context

                #region Factions
                writer.Write(GlobalGameData.factionRelations.Count);
                foreach (string key in GlobalGameData.factionRelations.Keys) {
                    writer.Write(key);
                    writer.Write(GlobalGameData.factionRelations[key]);
                }
                #endregion

                #region Settings
                writer.WriteArray(GlobalGameData.audioMixerVolumes);
                #endregion

                #region Equips
                /* SLOTS
                headSlot
                neckSlot
                chestSlot
                shoulderSlot
                upperArmSlot
                elbowSlot
                forearmSlot
                handSlot
                fingerSlot
                backSlot
                stomachSlot
                waistSlot
                abdomenSlot
                hipSlot
                upperLegSlot
                kneeSlot
                lowerLegSlot
                footSlot
                toeSlot*/

                writer.Write(Item.items.FindIndex(item => item == GlobalGameData.headSlot));
                writer.Write(Item.items.FindIndex(item => item == GlobalGameData.neckSlot));
                writer.Write(Item.items.FindIndex(item => item == GlobalGameData.chestSlot));
                writer.Write(Item.items.FindIndex(item => item == GlobalGameData.shoulderSlot));
                writer.Write(Item.items.FindIndex(item => item == GlobalGameData.upperArmSlot));
                writer.Write(Item.items.FindIndex(item => item == GlobalGameData.elbowSlot));
                writer.Write(Item.items.FindIndex(item => item == GlobalGameData.forearmSlot));
                writer.Write(Item.items.FindIndex(item => item == GlobalGameData.handSlot));
                writer.Write(Item.items.FindIndex(item => item == GlobalGameData.fingerSlot));
                writer.Write(Item.items.FindIndex(item => item == GlobalGameData.backSlot));
                writer.Write(Item.items.FindIndex(item => item == GlobalGameData.stomachSlot));
                writer.Write(Item.items.FindIndex(item => item == GlobalGameData.waistSlot));
                writer.Write(Item.items.FindIndex(item => item == GlobalGameData.abdomenSlot));
                writer.Write(Item.items.FindIndex(item => item == GlobalGameData.hipSlot));
                writer.Write(Item.items.FindIndex(item => item == GlobalGameData.upperLegSlot));
                writer.Write(Item.items.FindIndex(item => item == GlobalGameData.kneeSlot));
                writer.Write(Item.items.FindIndex(item => item == GlobalGameData.lowerLegSlot));
                writer.Write(Item.items.FindIndex(item => item == GlobalGameData.footSlot));
                writer.Write(Item.items.FindIndex(item => item == GlobalGameData.toeSlot));

                writer.Write(EquinoxHandler.currentEquinox);
                #endregion
            } catch (Exception e) {
                Debug.LogError("Error creating data directory: " + e.Message);
            }
        }
    }

    public static class Logger {
        private static readonly string dataDirPath = Path.Combine(Application.persistentDataPath, "Logs");
        private static readonly string dataFileName = "data.log";  
        
        public static bool open = false;

        private static FileStream stream;
        private static StreamWriter writer;

        public static void StartLogging() {
            string fullPath = Path.Combine(dataDirPath, dataFileName);
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
                stream = new(fullPath, FileMode.Create);
                writer = new(stream);
                open = true;
            } catch (Exception e) {
                Debug.LogError("Error creating data directory: " + e.Message);
            }
        }

        public static void LogInfo(string message) {
            Log("[INFO] " + message);
        }
        
        public static void LogDebug(string message) {
            Log("[DEBUG] " + message);
        }
        
        public static void LogError(string message) {
            Log("[ERROR] " + message);
        }

        public static void Log(string message) {
            writer.WriteLine(message);
            writer.Flush();
        }

        public static void StopLogging() {
            open = false;
            if (stream == null) {
                return;
            }
            writer.Close();
            stream.Close();
        }
    }

    public static class BinaryHandlerExtensions {
        /// <summary>
        /// Writes an array of booleans to the current stream.
        /// </summary>
        /// <param name="writer">The binary writer to write to.</param>
        /// <param name="array">The array of booleans to write to the stream.</param>
        public static void WriteArray(this BinaryWriter writer, bool[] array) {
            writer.Write(array.Length);
            for (int i = 0; i < array.Length; i++) {
                writer.Write(array[i]);
            }
        }

        /// <summary>
        /// Reads an array of booleans from the current stream.
        /// </summary>
        /// <param name="reader">The binary reader to read from.</param>
        /// <param name="array">The array to read into.</param>
        public static void ReadArray(this BinaryReader reader, ref bool[] array, int lengthMin = 0) {
            int length = reader.ReadInt32();
            array = new bool[length < lengthMin ? lengthMin : length];
            for (int i = 0; i < length; i++) {
                array[i] = reader.ReadBoolean();
            }
        }

        /// <summary>
        /// Writes the length of the provided array and then writes each element of the array to the binary stream.
        /// </summary>
        /// <param name="writer">The BinaryWriter instance to write the data to.</param>
        /// <param name="array">The array of integers to write to the stream.</param>
        public static void WriteArray(this BinaryWriter writer, int[] array) {
            writer.Write(array.Length);
            for (int i = 0; i < array.Length; i++) {
                writer.Write(array[i]);
            }
        }

        /// <summary>
        /// Reads an array of integers from the binary stream and initializes the provided array reference with the read values.
        /// </summary>
        /// <param name="reader">The BinaryReader instance to read the data from.</param>
        /// <param name="array">The reference to the integer array to populate with data from the stream.</param>
        public static void ReadArray(this BinaryReader reader, ref int[] array, int lengthMin = 0) {
            int length = reader.ReadInt32();
            array = new int[length < lengthMin ? lengthMin : length];
            for (int i = 0; i < length; i++) {
                array[i] = reader.ReadInt32();
            }
        }

        public static void WriteArray(this BinaryWriter writer, float[] array) {
            writer.Write(array.Length);
            for (int i = 0; i < array.Length; i++) {
                writer.Write(array[i]);
            }
        }

        public static void ReadArray(this BinaryReader reader, ref float[] array, int lengthMin = 0) {
            int length = reader.ReadInt32();
            array = new float[length < lengthMin ? lengthMin : length];
            for (int i = 0; i < length; i++) {
                array[i] = reader.ReadSingle();
            }
        }
    }

    public static class ListExtensions {
        public static T GetSafe<T>(this List<T> list, int index, T defaultReturn) {
            return list.Count <= index || index < 0 ? defaultReturn : list[index];
        }
    }

    [Serializable]
    public class DataPrereq<T> {
        public List<WeaponType> validWeapons = new();
        public List<CriteriaHolder<PerkWithLevel>> perks = new();
        public int minPhase = 0;
        public int maxPhase = int.MaxValue;
        public T data;

        public DataPrereq(T data) {
            this.data = data;
        }

        public bool Evaluate(GlobalGameData globalGameData) {
            if (globalGameData.phaseManager.GetPhase() > maxPhase || globalGameData.phaseManager.GetPhase() < minPhase || (validWeapons.Count > 0 && !validWeapons.Contains(globalGameData.player.currentWeapon))) {
                return false;
            }

            List<PerkWithLevel> found = perks.ConvertAll((x) => x.data);

            foreach (CriteriaHolder<PerkWithLevel> criteriaHolder in perks) {
                foreach (PerkWithLevel perkWithLevel in globalGameData.player.perkManager.unlockedPerks) {
                    if (criteriaHolder.data.perk == perkWithLevel.perk) {
                        switch (criteriaHolder.criteria) {
                            case SelectionCriteria.REQUIRED:
                                if (perkWithLevel.level < criteriaHolder.data.level) {
                                    return false;
                                } else {
                                    found.Remove(criteriaHolder.data);
                                }
                                break;
                            case SelectionCriteria.ABSENT:
                                if (perkWithLevel.level >= criteriaHolder.data.level) {
                                    return false;
                                }
                                break;
                        }
                        break;
                    }
                }
            }

            return found.Count == 0;
        }
    }

    [Serializable]
    public class CriteriaHolder<T> {
        public SelectionCriteria criteria;
        public T data;
    }

    [Serializable]
    public enum SelectionCriteria {
        REQUIRED,
        ABSENT
    }
}