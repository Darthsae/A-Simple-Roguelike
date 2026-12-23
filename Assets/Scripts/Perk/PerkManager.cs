using System.Collections.Generic;
using UnityEngine;
using ASimpleRoguelike.Entity;
using UnityEngine.Events;

namespace ASimpleRoguelike.Perk {
    [System.Serializable]
    public enum GodState {
        NONE,
        NOTICED,
        OBSERVED,
        INCURSED,
        ALL
    }

    public class PerkManager : MonoBehaviour {
        [ContextMenu("Add Perk")]
        void AddPerk() {
            BeginPerkChoice();
        }

        public UnityEvent tempEvent;

        public List<StringToInt> perkNumbers = new();

        public static bool poppedTemporal = false;
        public static GodState godsAttention = GodState.NONE;
        public static int spawnerMaxMultiplier = 1;

        public int thrallCount = 0;

        [Header("These are util stuff for zones")]
        public GameObject healthZone;
        public GameObject speedZone;

        public Player player;
        public List<PerkWithLevel> unlockedPerks = new();

        public List<PerkCardDisplay> perkCards = new();

        public List<RotationHolder> spawnedRotating = new();

        public PhaseManager phaseManager;

        public GameObject graveThrall;

        public GameObject perkChoiceUI;
        public GameObject perkDisplayUI;

        public GameObject lightningBolt;
        
        public GameObject mace;

        public List<PerkTimerHolder> times = new();
        public List<string> onKills;

        public void OpenPerkDisplayUI() {
            perkChoiceUI.SetActive(true);
            Cursor.visible = true;
        }

        public void ClosePerkDisplayUI() {
            perkChoiceUI.SetActive(false);
            Cursor.visible = false;
        }

        public void BeginPerkChoice() {
            if (!GlobalGameData.pauseReasons.Contains("Perk Choice Menu")) {
                GlobalGameData.AddPauseReason("Perk Choice Menu");
            }
            List<PerkData> perks = new();
            int temper = 0;
            for (int i = 0; i < perkCards.Count; i++) {
                PerkData perkOption = PerkData.GetRandomValidPerk(unlockedPerks, phaseManager.GetPhase(), perks);

                if (perkOption == null) break;

                temper++;
            
                perkCards[i].SetData(perkOption, GetPerkCount(perkOption) + 1);
                perkCards[i].gameObject.SetActive(true);

                perks.Add(perkOption);
            }

            if (temper == 0) {
                GlobalGameData.RemovePauseReason("Perk Choice Menu");
                ClosePerkDisplayUI();
            } else {
                OpenPerkDisplayUI();
            }
        }

        public void ForcedPerkChoice(List<PerkData> perkers) {
            print("Enforcement");
            if (!GlobalGameData.pauseReasons.Contains("Perk Choice Menu")) {
                GlobalGameData.AddPauseReason("Perk Choice Menu");
            }
            List<PerkData> perks = new();
            int temper = 0;
            for (int i = 0; i < perkCards.Count; i++) {
                PerkData perkOption = PerkData.GetRandomValidFromListPerk(perkers, perks);
                print("Testing a perk.");

                if (perkOption == null) break;
                print("Perk was valid.");

                temper++;
            
                perkCards[i].SetData(perkOption, GetPerkCount(perkOption) + 1);
                perkCards[i].gameObject.SetActive(true);

                perks.Add(perkOption);
            }

            print("Temper: " + temper);

            if (temper == 0) {
                print("No menu.");
                GlobalGameData.RemovePauseReason("Perk Choice Menu");
                ClosePerkDisplayUI();
            } else {
                print("Yes menu.");
                OpenPerkDisplayUI();
            }
        }

        public int GetPerkCount(PerkData perkData) {
            int index = unlockedPerks.FindIndex((perk) => perk.perk == perkData);
            return index == -1 ? 0 : unlockedPerks[index].level;
        }

        public void SelectedPerk(PerkData perkData1) {
            perkChoiceUI.SetActive(false);

            if (tempEvent != null) {
                tempEvent.Invoke();
                tempEvent.RemoveAllListeners();
            }

            PerkData.perks.TryGetValue(perkData1, out PerkData perkData);

            int index = unlockedPerks.FindIndex((perk) => perk.perk == perkData);
            if (index == -1) { 
                unlockedPerks.Add(new PerkWithLevel(perkData, 1));
                if (perkData.updateType != UpdateType.None) {
                    times.Add(new PerkTimerHolder() {
                        time = perkData.timers[0],
                        timeOnSet = perkData.timers[0],
                        perkName = perkData.name
                    });
                    //Debug.Log(perkData.name + " " + perkData.timers[0]);
                }

                if (perkData.onKill != KillType.None) {
                    onKills.Add(perkData.name);
                }

                switch (perkData.name) {
                    case "Reaper":
                        for (int i = 0; i < 3; i++) {
                            AddRotating(Instantiate(spawnedRotating[0].prefab, player.transform.position, Quaternion.identity), 0);
                        }
                        break;
                    case "As Above So Below":
                        godsAttention = GodState.NOTICED;
                        break;
                    case "Stalwart":
                        player.health.SetMaxHealth(player.health.maxHealth * 2);
                        break;
                    case "Temporal Backlash":
                        player.health.PreHealthZero += (int health, out int newHealth) => {
                            newHealth = 0;
                            if (poppedTemporal) 
                                return true;
                            poppedTemporal = true;
                            newHealth = 50;

                            unlockedPerks.Clear();
                            unlockedPerks.Add(new PerkWithLevel(perkData, 1));
                            onKills.Clear();
                            perkNumbers.Clear();
                            times.Clear();

                            for (int i = 0; i < spawnedRotating.Count; i++) {
                                foreach (GameObject obj in spawnedRotating[i].spawnedRotating) {
                                    Destroy(obj);
                                }
                                spawnedRotating[i].spawnedRotating.Clear();
                            }

                            player.health.SetMaxHealth(100);

                            return false;
                        };
                        break;
                    case "Fateweavers Gamble":
                        BeginPerkChoice();
                        return;
                    case "Bone Shield":
                        perkNumbers.Add(new StringToInt("Bone Shield", 3));
                        break;
                    case "Mace of the Gods":
                        mace.SetActive(true);
                        break;
                }
            } else {
                unlockedPerks[index].level++;
                switch (perkData.name) {
                    case "Bone Shield":
                        perkNumbers.Find((stringToInt) => stringToInt.perkName == "Bone Shield").number += 1;
                        break;
                    case "Mace of the Gods":
                        mace.GetComponent<ChainRotater>().NewChild();
                        break;
                }
            }

            foreach (PerkCardDisplay card in perkCards) {
                card.gameObject.SetActive(false);
            }

            GlobalGameData.RemovePauseReason("Perk Choice Menu");
        }

        public void AddRotating(GameObject scythe, int indice) {
            spawnedRotating[indice].spawnedRotating.Add(scythe);

            for (int i = 0; i < spawnedRotating[indice].spawnedRotating.Count; i++) {
                RotateAround rotater = spawnedRotating[indice].spawnedRotating[i].GetComponent<RotateAround>();

                rotater.rotateAroundTransform = player.transform;
                rotater.offset = spawnedRotating[indice].offset;
                rotater.rotationOffset = 360 / spawnedRotating[indice].spawnedRotating.Count * i;
            }
        }

        public void Update() {
            float delta = !GlobalGameData.isPaused ? Time.deltaTime : 0;

            if (times == null) return;

            for (int i = 0; i < times.Count; i++) {
                if (times[i].time > 0) {
                    times[i].time -= delta;
                } else {
                    times[i].time = times[i].timeOnSet;

                    if (times[i].perkName != null) {
                        PerkWithLevel perk = unlockedPerks.Find((perk) => perk.perk.name == times[i].perkName);
                        if (perk != null) {
                            switch (perk.perk.updateType) {
                                case UpdateType.Regeneration:
                                    player.health.ChangeHealth(perk.level);
                                    break;
                                case UpdateType.DamageZone:
                                    int damage = times[i].perkName switch {
                                        "Electric" => 10,
                                        _ => 0
                                    };
                                    float radius = times[i].perkName switch {
                                        "Electric" => 2.5f + 0.1f * (perk.level - 1),
                                        _ => 0
                                    };

                                    foreach (Collider2D col in Physics2D.OverlapCircleAll(player.transform.position, radius)) {
                                        if (col.TryGetComponent<Enemy>(out var enemy)) {
                                            enemy.DirectDamage(-damage);
                                        }
                                    }
                                    break;
                                case UpdateType.Custom:
                                    switch (times[i].perkName) {
                                        case "Chain Lightning":
                                            Instantiate(lightningBolt, player.transform.position, Quaternion.identity).GetComponent<ChainDamage>().Init(null, 2 + 1 * (perk.level - 1), 7.5f + 0.5f * (perk.level - 1), -(15 + 5 * (perk.level - 1)));
                                            break;
                                        case "Bone Shield":
                                            if (spawnedRotating[1].spawnedRotating.Count < (2 + perk.level)) {
                                                AddRotating(Instantiate(spawnedRotating[1].prefab, player.transform.position, Quaternion.identity), 1);
                                            }
                                            break;
                                    }
                                    break;
                            }
                        }
                    }
                }
            }
        }
    }

    [System.Serializable]
    public class PerkTimerHolder {
        public float time;
        public float timeOnSet;
        public string perkName;
    }

    [System.Serializable]
    public class RotationHolder {
        public List<GameObject> spawnedRotating;
        public GameObject prefab;
        public float offset;
    }

    [System.Serializable]
    public class StringToInt {
        public string perkName;
        public int number;

        public StringToInt(string perkName, int number) {
            this.perkName = perkName;
            this.number = number;
        }
    }
}