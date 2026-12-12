using System;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGodGo.Bureau
{
    public class BureauState
    {
        public const string StorageKey = "GhostGodGo.BureauDesk.v1";

        private BureauDatabase _db;
        public CareerSaveData Data { get; private set; }

        public BureauState(BureauDatabase db)
        {
            _db = db;
            Data = CreateCareer("Clerk");
        }

        public void SetDatabase(BureauDatabase db)
        {
            _db = db;
        }

        public static CareerSaveData CreateCareer(string playerName = "Clerk")
        {
            string trimmed = string.IsNullOrWhiteSpace(playerName) ? "Clerk" : playerName.Trim();
            return new CareerSaveData
            {
                version = 1,
                playerName = trimmed,
                stage = "title",
                chapterId = "",
                chapterRecords = new List<ChapterRecord>(),
                stack = new List<string>(),
                activeDossierId = "",
                activeStamp = "",
                imprints = new List<StampImprint>(),
                activeRedactedPassages = new List<string>(),
                archiveIntegrity = 10,
                hasBooklet = false,
                booklet = new BookletState(),
                activeHearingId = "",
                passageIds = new List<string>(),
                redactedIds = new List<string>(),
                admittedIds = new List<string>(),
                signed = false
            };
        }

        public void ResetCareer(string playerName = "Clerk")
        {
            Data = CreateCareer(playerName);
            PlayerPrefs.DeleteKey(StorageKey);
            PlayerPrefs.Save();
        }

        public ChapterData CurrentChapter
        {
            get { return _db != null ? _db.GetChapter(Data.chapterId) : null; }
        }

        public ChapterRecord GetRecord(string chapterId)
        {
            if (Data == null || Data.chapterRecords == null || string.IsNullOrEmpty(chapterId)) return null;
            for (int i = 0; i < Data.chapterRecords.Count; i++)
            {
                if (Data.chapterRecords[i] != null && Data.chapterRecords[i].chapterId == chapterId)
                    return Data.chapterRecords[i];
            }
            return null;
        }

        public ChapterRecord CurrentRecord
        {
            get { return GetRecord(Data.chapterId); }
        }

        private void SetRecord(ChapterRecord record)
        {
            if (Data.chapterRecords == null) Data.chapterRecords = new List<ChapterRecord>();
            for (int i = 0; i < Data.chapterRecords.Count; i++)
            {
                if (Data.chapterRecords[i] != null && Data.chapterRecords[i].chapterId == record.chapterId)
                {
                    Data.chapterRecords[i] = record;
                    return;
                }
            }
            Data.chapterRecords.Add(record);
        }

        private void ClearDesk()
        {
            Data.stack = new List<string>();
            Data.activeDossierId = "";
            Data.activeStamp = "";
            Data.imprints = new List<StampImprint>();
            Data.activeRedactedPassages = new List<string>();
            Data.hasBooklet = false;
            Data.booklet = new BookletState();
        }

        private void ClearHearing()
        {
            Data.activeHearingId = "";
            Data.passageIds = new List<string>();
            Data.redactedIds = new List<string>();
            Data.admittedIds = new List<string>();
            Data.signed = false;
        }

        public bool StartChapter(string chapterId)
        {
            if (_db == null) return false;
            ChapterData chapter = _db.GetChapter(chapterId);
            if (chapter == null) return false;

            int chapterIndex = _db.GetChapterIndex(chapterId);
            List<string> followUps = new List<string>();
            HashSet<string> seenFollowUps = new HashSet<string>();

            for (int i = 0; i < chapterIndex; i++)
            {
                ChapterData earlier = _db.chapters[i];
                ChapterRecord earlierRec = GetRecord(earlier.id);
                if (earlierRec == null || earlierRec.dossiers == null) continue;
                for (int d = 0; d < earlierRec.dossiers.Count; d++)
                {
                    FiledDossierRecord filed = earlierRec.dossiers[d];
                    DossierData dossier = _db.GetDossier(filed.id);
                    if (dossier == null) continue;
                    OutcomeData outcome = dossier.GetOutcome(filed.heading);
                    if (outcome != null && !string.IsNullOrEmpty(outcome.triggersFollowUp))
                    {
                        DossierData fu = _db.GetDossier(outcome.triggersFollowUp);
                        if (fu != null && fu.chapterId == chapterId && seenFollowUps.Add(fu.id))
                            followUps.Add(fu.id);
                    }
                }
            }

            // Direct chapter-select jump without preceding files injects canonical default follow-up.
            ChapterRecord immediatePrev = chapterIndex > 0 ? GetRecord(_db.chapters[chapterIndex - 1].id) : null;
            bool hasPrecedingFiles = immediatePrev != null && immediatePrev.dossiers != null && immediatePrev.dossiers.Count > 0;
            if (followUps.Count == 0 && !hasPrecedingFiles && !string.IsNullOrEmpty(chapter.defaultFollowUp))
            {
                if (_db.GetDossier(chapter.defaultFollowUp) != null && seenFollowUps.Add(chapter.defaultFollowUp))
                    followUps.Add(chapter.defaultFollowUp);
            }

            List<string> roster = new List<string>();
            if (chapter.stackIds != null)
            {
                for (int i = 0; i < chapter.stackIds.Length; i++)
                {
                    if (!string.IsNullOrEmpty(chapter.stackIds[i]))
                        roster.Add(chapter.stackIds[i]);
                }
            }
            for (int i = 0; i < followUps.Count; i++)
                roster.Add(followUps[i]);

            SetRecord(new ChapterRecord
            {
                chapterId = chapterId,
                roster = roster,
                dossiers = new List<FiledDossierRecord>(),
                hearings = new List<FiledHearingRecord>(),
                bombshellChoice = "",
                reworked = false,
                shiftEnded = false,
                complete = false
            });

            ClearDesk();
            ClearHearing();
            Data.chapterId = chapterId;
            if (Data.seenIntroChapters == null) Data.seenIntroChapters = new List<string>();
            Data.stage = Data.seenIntroChapters.Contains(chapterId) ? "briefing" : "chapter-intro";
            Save();
            return true;
        }

        public bool DismissChapterIntro()
        {
            if (Data == null || Data.stage != "chapter-intro") return false;
            if (Data.seenIntroChapters == null) Data.seenIntroChapters = new List<string>();
            if (!string.IsNullOrEmpty(Data.chapterId) && !Data.seenIntroChapters.Contains(Data.chapterId))
                Data.seenIntroChapters.Add(Data.chapterId);
            Data.stage = "briefing";
            Save();
            return true;
        }

        public bool ClockIn()
        {
            if (Data.stage != "briefing") return false;
            ChapterRecord rec = CurrentRecord;
            if (rec == null) return false;

            Data.stage = "desk";
            Data.stack = new List<string>(rec.roster);
            if (Data.pendingPetition && !Data.petitionResolved && Data.stack.Count > 0)
            {
                Data.returnStageAfterEvent = "desk";
                Data.stage = "petition";
            }
            Save();
            return true;
        }

        public bool DrawNextDossier()
        {
            if (Data.stage != "desk" || !string.IsNullOrEmpty(Data.activeDossierId) || Data.stack == null || Data.stack.Count == 0)
                return false;

            string nextId = Data.stack[0];
            Data.stack.RemoveAt(0);
            Data.activeDossierId = nextId;
            Data.activeStamp = "";
            Data.imprints = new List<StampImprint>();
            Data.activeRedactedPassages = new List<string>();

            DossierData dossier = _db.GetDossier(nextId);
            if (dossier != null && dossier.isTwineBooklet && _db.twine != null)
            {
                Data.hasBooklet = true;
                Data.booklet = new BookletState
                {
                    nodeId = string.IsNullOrEmpty(_db.twine.start) ? "intro" : _db.twine.start,
                    endingId = ""
                };
            }
            else
            {
                Data.hasBooklet = false;
                Data.booklet = new BookletState();
            }

            Save();
            return true;
        }

        public bool IsBookletLockedForStamping()
        {
            return Data.hasBooklet && Data.booklet != null && Data.booklet.nodeId != "epilogue";
        }

        public bool AdvanceBooklet(string targetNodeId)
        {
            if (Data.stage != "desk" || !Data.hasBooklet || _db == null || _db.twine == null)
                return false;

            string currentId = Data.booklet.nodeId;
            TwineNodeData currentNode = _db.twine.GetNode(currentId);
            if (currentNode == null || currentNode.choices == null) return false;

            bool validChoice = false;
            for (int i = 0; i < currentNode.choices.Length; i++)
            {
                if (currentNode.choices[i] != null && currentNode.choices[i].to == targetNodeId)
                {
                    validChoice = true;
                    break;
                }
            }
            if (!validChoice) return false;

            Data.booklet = new BookletState
            {
                nodeId = targetNodeId,
                endingId = targetNodeId == "epilogue" ? currentId : ""
            };
            Save();
            return true;
        }

        public bool ReplayBooklet()
        {
            if (!Data.hasBooklet || Data.booklet == null || Data.booklet.nodeId != "epilogue" || _db == null || _db.twine == null)
                return false;

            Data.booklet = new BookletState
            {
                nodeId = string.IsNullOrEmpty(_db.twine.start) ? "intro" : _db.twine.start,
                endingId = ""
            };
            Data.imprints = new List<StampImprint>();
            Data.activeStamp = "";
            Save();
            return true;
        }

        public PunishmentConfig Config
        {
            get { return _db != null && _db.punishmentConfig != null ? _db.punishmentConfig : new PunishmentConfig(); }
        }

        public int MaxRedactionsPerFile
        {
            get { return Mathf.Max(1, Config.baseRedactionsPerFile - (Data != null ? Data.demotions * Config.demotionRedactionPenalty : 0)); }
        }

        public int RemainingRedactionsOnActiveDossier
        {
            get
            {
                int used = Data != null && Data.activeRedactedPassages != null ? Data.activeRedactedPassages.Count : 0;
                return Mathf.Max(0, MaxRedactionsPerFile - used);
            }
        }

        public bool IsPassageRestored(string passageId)
        {
            return Data != null && Data.restoredPassageIds != null
                && !string.IsNullOrEmpty(passageId) && Data.restoredPassageIds.Contains(passageId);
        }

        public bool IsDossierPassageRedacted(string passageId)
        {
            return Data != null && Data.activeRedactedPassages != null
                && !string.IsNullOrEmpty(passageId) && Data.activeRedactedPassages.Contains(passageId);
        }

        public List<DossierPassageData> GetConflictingPassages(string heading)
        {
            List<DossierPassageData> conflicts = new List<DossierPassageData>();
            if (Data == null || Data.stage != "desk" || string.IsNullOrEmpty(Data.activeDossierId) || string.IsNullOrEmpty(heading) || _db == null)
                return conflicts;

            DossierData dossier = _db.GetDossier(Data.activeDossierId);
            if (dossier == null || dossier.testimonyPassages == null) return conflicts;

            for (int i = 0; i < dossier.testimonyPassages.Length; i++)
            {
                DossierPassageData p = dossier.testimonyPassages[i];
                if (p == null) continue;
                if (IsDossierPassageRedacted(p.id)) continue;
                if (p.ConflictsWith(heading)) conflicts.Add(p);
            }
            return conflicts;
        }

        public bool CanStampActiveDossier(string heading)
        {
            if (Data == null || Data.stage != "desk" || string.IsNullOrEmpty(Data.activeDossierId)) return false;
            if (!BureauHeadings.IsValid(heading)) return false;
            if (IsBookletLockedForStamping()) return false;
            return GetConflictingPassages(heading).Count == 0;
        }

        public bool RedactDossierPassage(string passageId)
        {
            if (Data == null || Data.stage != "desk" || string.IsNullOrEmpty(Data.activeDossierId) || string.IsNullOrEmpty(passageId))
                return false;
            DossierData dossier = _db != null ? _db.GetDossier(Data.activeDossierId) : null;
            if (dossier == null || dossier.testimonyPassages == null) return false;

            bool exists = false;
            for (int i = 0; i < dossier.testimonyPassages.Length; i++)
            {
                if (dossier.testimonyPassages[i] != null && dossier.testimonyPassages[i].id == passageId)
                {
                    exists = true;
                    break;
                }
            }
            if (!exists) return false;

            if (Data.activeRedactedPassages == null) Data.activeRedactedPassages = new List<string>();
            if (Data.activeRedactedPassages.Contains(passageId)) return false; // already permanently redacted
            if (RemainingRedactionsOnActiveDossier <= 0) return false; // demotion / per-file stroke limit reached

            Data.activeRedactedPassages.Add(passageId);
            if (Data.restoredPassageIds != null) Data.restoredPassageIds.Remove(passageId);
            Data.archiveIntegrity = Mathf.Max(0, Data.archiveIntegrity - 1);
            if (Data.redactionLog == null) Data.redactionLog = new List<RedactedEntry>();
            Data.redactionLog.Add(new RedactedEntry
            {
                chapterId = Data.chapterId,
                dossierId = Data.activeDossierId,
                hearingId = "",
                passageId = passageId,
                isHearing = false
            });
            TryTriggerRedactionAudit();
            Save();
            return true;
        }

        private bool TryTriggerRedactionAudit()
        {
            if (Data == null || Data.auditTriggered || Data.redactionLog == null) return false;
            if (Data.redactionLog.Count < Config.auditThreshold) return false;

            Data.auditTriggered = true;
            Data.obediencePenalty += Config.auditObediencePenalty;
            if (Data.restoredPassageIds == null) Data.restoredPassageIds = new List<string>();
            Data.lastAuditRestoredIds = new List<string>();

            int toRestore = Mathf.Min(Config.auditRestoreCount, Data.redactionLog.Count);
            for (int i = 0; i < toRestore; i++)
            {
                RedactedEntry entry = Data.redactionLog[Data.redactionLog.Count - 1 - i];
                if (entry == null || string.IsNullOrEmpty(entry.passageId)) continue;
                RestoreRedactedEntry(entry);
                if (!Data.restoredPassageIds.Contains(entry.passageId))
                    Data.restoredPassageIds.Add(entry.passageId);
                Data.lastAuditRestoredIds.Add(entry.passageId);
            }

            Data.returnStageAfterEvent = Data.stage;
            Data.stage = "audit";
            return true;
        }

        private void RestoreRedactedEntry(RedactedEntry entry)
        {
            if (entry.isHearing)
            {
                if (Data.redactedIds != null) Data.redactedIds.Remove(entry.passageId);
                ChapterRecord rec = GetRecord(entry.chapterId);
                if (rec != null && rec.hearings != null)
                {
                    for (int h = 0; h < rec.hearings.Count; h++)
                    {
                        if (rec.hearings[h] != null && rec.hearings[h].id == entry.hearingId && rec.hearings[h].redactedIds != null)
                            rec.hearings[h].redactedIds.Remove(entry.passageId);
                    }
                }
            }
            else
            {
                if (Data.activeRedactedPassages != null) Data.activeRedactedPassages.Remove(entry.passageId);
                ChapterRecord rec = GetRecord(entry.chapterId);
                if (rec != null && rec.dossiers != null)
                {
                    for (int d = 0; d < rec.dossiers.Count; d++)
                    {
                        if (rec.dossiers[d] != null && rec.dossiers[d].id == entry.dossierId && rec.dossiers[d].redactedPassageIds != null)
                            rec.dossiers[d].redactedPassageIds.Remove(entry.passageId);
                    }
                }
            }
        }

        public bool DismissAudit()
        {
            if (Data == null || Data.stage != "audit") return false;
            Data.stage = string.IsNullOrEmpty(Data.returnStageAfterEvent) ? "desk" : Data.returnStageAfterEvent;
            Data.returnStageAfterEvent = "";
            Save();
            return true;
        }

        public bool StampActiveDossier(string heading, float normX, float normY)
        {
            if (!CanStampActiveDossier(heading)) return false;

            float cx = Mathf.Clamp01(normX);
            float cy = Mathf.Clamp01(normY);
            Data.activeStamp = heading;
            if (Data.imprints == null) Data.imprints = new List<StampImprint>();
            Data.imprints.Add(new StampImprint { heading = heading, x = cx, y = cy });
            Save();
            return true;
        }

        public TurnInResult TurnInDossier()
        {
            TurnInResult res = new TurnInResult { ok = false, queuedFollowUp = "", triggeredBombshell = false };
            if (Data.stage != "desk" || string.IsNullOrEmpty(Data.activeDossierId) || string.IsNullOrEmpty(Data.activeStamp))
                return res;

            DossierData dossier = _db.GetDossier(Data.activeDossierId);
            OutcomeData outcome = dossier != null ? dossier.GetOutcome(Data.activeStamp) : null;
            ChapterRecord rec = CurrentRecord;
            if (rec == null || dossier == null || outcome == null) return res;

            rec.dossiers.Add(new FiledDossierRecord
            {
                id = Data.activeDossierId,
                heading = Data.activeStamp,
                imprints = new List<StampImprint>(Data.imprints),
                redactedPassageIds = Data.activeRedactedPassages != null ? new List<string>(Data.activeRedactedPassages) : new List<string>(),
                twineEnding = Data.hasBooklet && Data.booklet != null ? (Data.booklet.endingId ?? "") : ""
            });

            // Populace grievance: +1 when stamping a flagged community practice as "superstition"
            if (Data.activeStamp == "superstition" && dossier.harmfulSuperstition)
            {
                Data.grievanceCounter++;
                if (Data.grievanceCounter >= Config.grievanceThreshold && !Data.petitionResolved)
                    Data.pendingPetition = true;
            }

            Data.activeDossierId = "";
            Data.activeStamp = "";
            Data.imprints = new List<StampImprint>();
            Data.activeRedactedPassages = new List<string>();
            Data.hasBooklet = false;
            Data.booklet = new BookletState();

            // Force Petition at the Office Door before the next dossier if grievance threshold was hit
            if (Data.pendingPetition && !Data.petitionResolved && Data.stack != null && Data.stack.Count > 0)
            {
                Data.returnStageAfterEvent = "desk";
                Data.stage = "petition";
            }

            res.ok = true;
            res.queuedFollowUp = outcome.triggersFollowUp ?? "";
            res.triggeredBombshell = outcome.hasBombshell;
            Save();
            return res;
        }

        public bool ResolvePetition(string choice)
        {
            if (Data == null || Data.stage != "petition") return false;
            if (choice == "capitulate")
            {
                int undoRemaining = Config.capitulateUndoCount;
                ChapterRecord rec = CurrentRecord;
                if (rec != null && rec.dossiers != null)
                {
                    while (undoRemaining > 0 && rec.dossiers.Count > 0)
                    {
                        FiledDossierRecord last = rec.dossiers[rec.dossiers.Count - 1];
                        rec.dossiers.RemoveAt(rec.dossiers.Count - 1);
                        if (Data.stack == null) Data.stack = new List<string>();
                        Data.stack.Insert(0, last.id);
                        undoRemaining--;
                    }
                }
                Data.obediencePenalty += Config.capitulateObediencePenalty;
                Data.grievanceCounter = 0;
                Data.pendingPetition = false;
                Data.petitionResolved = true;
                Data.stage = string.IsNullOrEmpty(Data.returnStageAfterEvent) ? "desk" : Data.returnStageAfterEvent;
                Data.returnStageAfterEvent = "";
                Save();
                return true;
            }
            if (choice == "hold-firm")
            {
                Data.sympathyBottomedOut = true;
                Data.lockedObedientEnding = true;
                Data.hearingsDisabled = true;
                Data.pendingPetition = false;
                Data.petitionResolved = true;
                Data.stage = string.IsNullOrEmpty(Data.returnStageAfterEvent) ? "desk" : Data.returnStageAfterEvent;
                Data.returnStageAfterEvent = "";
                Save();
                return true;
            }
            return false;
        }

        public List<BombshellItem> GetBombshellItems()
        {
            List<BombshellItem> items = new List<BombshellItem>();
            ChapterRecord rec = CurrentRecord;
            if (rec == null || rec.dossiers == null || _db == null) return items;

            for (int i = 0; i < rec.dossiers.Count; i++)
            {
                FiledDossierRecord filed = rec.dossiers[i];
                DossierData dossier = _db.GetDossier(filed.id);
                OutcomeData outcome = dossier != null ? dossier.GetOutcome(filed.heading) : null;
                if (outcome != null && outcome.hasBombshell)
                {
                    items.Add(new BombshellItem
                    {
                        dossierId = filed.id,
                        heading = filed.heading,
                        headline = outcome.bombshellHeadline ?? "Urgent Dispatch",
                        body = outcome.bombshellBody ?? ""
                    });
                }
            }
            return items;
        }

        public ClockOutResult ClockOut()
        {
            ClockOutResult res = new ClockOutResult
            {
                ok = false,
                hasBombshell = false,
                bombshellItems = new List<BombshellItem>()
            };

            if (Data.stage != "desk" || !string.IsNullOrEmpty(Data.activeDossierId) || (Data.stack != null && Data.stack.Count > 0))
                return res;

            ChapterRecord rec = CurrentRecord;
            if (rec == null) return res;

            rec.shiftEnded = true;
            Data.stage = "consequences";
            res.ok = true;
            res.bombshellItems = GetBombshellItems();
            res.hasBombshell = res.bombshellItems.Count > 0;
            Save();
            return res;
        }

        private void OpenHearing(string hearingId)
        {
            ClearHearing();
            Data.stage = "hearing";
            Data.activeHearingId = hearingId;
            HearingData h = _db.GetHearing(hearingId);
            if (h != null && h.passages != null)
            {
                for (int i = 0; i < h.passages.Length; i++)
                {
                    if (h.passages[i] != null && !string.IsNullOrEmpty(h.passages[i].id))
                        Data.passageIds.Add(h.passages[i].id);
                }
            }
        }

        public bool ProceedFromConsequences()
        {
            if (Data.stage != "consequences") return false;
            ChapterData ch = CurrentChapter;
            if (ch == null) return false;

            if (GetBombshellItems().Count > 0)
            {
                Data.stage = "bombshell";
            }
            else if (!Data.hearingsDisabled && ch.hearingIds != null && ch.hearingIds.Length > 0)
            {
                OpenHearing(ch.hearingIds[0]);
            }
            else
            {
                FinishChapter();
            }

            Save();
            return true;
        }

        public bool ResolveBombshell(string choice)
        {
            if ((Data.stage != "consequences" && Data.stage != "bombshell") || GetBombshellItems().Count == 0)
                return false;

            ChapterRecord rec = CurrentRecord;
            ChapterData ch = CurrentChapter;
            if (rec == null || ch == null) return false;

            if (choice == "rework")
            {
                List<string> savedRoster = new List<string>(rec.roster);
                SetRecord(new ChapterRecord
                {
                    chapterId = Data.chapterId,
                    roster = savedRoster,
                    dossiers = new List<FiledDossierRecord>(),
                    hearings = new List<FiledHearingRecord>(),
                    bombshellChoice = "rework",
                    reworked = true,
                    shiftEnded = false,
                    complete = false
                });
                ClearDesk();
                ClearHearing();
                Data.stage = "briefing";
                Save();
                return true;
            }
            if (choice == "stand")
            {
                rec.bombshellChoice = "stand";
                if (!Data.hearingsDisabled && ch.hearingIds != null && ch.hearingIds.Length > 0)
                    OpenHearing(ch.hearingIds[0]);
                else
                    FinishChapter();
                Save();
                return true;
            }
            return false;
        }

        public bool AdmitHearingPassage(string passageId)
        {
            if (Data.stage != "hearing" || string.IsNullOrEmpty(passageId) || !Data.passageIds.Contains(passageId))
                return false;
            if (Data.redactedIds != null && Data.redactedIds.Contains(passageId))
                return false; // Permanently redacted lines cannot be re-admitted
            if (Data.admittedIds == null) Data.admittedIds = new List<string>();
            if (!Data.admittedIds.Contains(passageId))
            {
                Data.admittedIds.Add(passageId);
                Save();
                return true;
            }
            return false;
        }

        private void RecordHearingRedactionEffects(string passageId)
        {
            if (Data.restoredPassageIds != null) Data.restoredPassageIds.Remove(passageId);
            Data.archiveIntegrity = Mathf.Max(0, Data.archiveIntegrity - 1);

            HearingData h = _db != null ? _db.GetHearing(Data.activeHearingId) : null;
            if (h != null && h.passages != null)
            {
                for (int i = 0; i < h.passages.Length; i++)
                {
                    if (h.passages[i] != null && h.passages[i].id == passageId && h.passages[i].sensitive)
                    {
                        Data.grievanceCounter++;
                        if (Data.grievanceCounter >= Config.grievanceThreshold && !Data.petitionResolved)
                            Data.pendingPetition = true;
                        break;
                    }
                }
            }

            if (Data.redactionLog == null) Data.redactionLog = new List<RedactedEntry>();
            Data.redactionLog.Add(new RedactedEntry
            {
                chapterId = Data.chapterId,
                dossierId = "",
                hearingId = Data.activeHearingId,
                passageId = passageId,
                isHearing = true
            });
            TryTriggerRedactionAudit();
        }

        public bool RedactHearingPassagePermanent(string passageId)
        {
            if (Data.stage != "hearing" || string.IsNullOrEmpty(passageId) || !Data.passageIds.Contains(passageId))
                return false;
            if (Data.redactedIds == null) Data.redactedIds = new List<string>();
            if (Data.redactedIds.Contains(passageId)) return false;
            Data.redactedIds.Add(passageId);
            if (Data.admittedIds != null) Data.admittedIds.Remove(passageId);
            RecordHearingRedactionEffects(passageId);
            Save();
            return true;
        }

        public bool SetHearingRedactions(List<string> redactedIds)
        {
            if (Data.stage != "hearing" || redactedIds == null) return false;
            if (Data.redactedIds == null) Data.redactedIds = new List<string>();
            bool changed = false;
            for (int i = 0; i < redactedIds.Count; i++)
            {
                string id = redactedIds[i];
                if (Data.passageIds.Contains(id) && !Data.redactedIds.Contains(id))
                {
                    Data.redactedIds.Add(id);
                    if (Data.admittedIds != null) Data.admittedIds.Remove(id);
                    RecordHearingRedactionEffects(id);
                    changed = true;
                }
            }
            if (changed) Save();
            return true;
        }

        public bool SetHearingSignature(bool signed)
        {
            if (Data.stage != "hearing") return false;
            if (Data.signed == signed) return true;
            Data.signed = signed;
            Save();
            return true;
        }

        public bool SubmitHearing()
        {
            if (Data.stage != "hearing" || !Data.signed) return false;
            HearingData h = _db.GetHearing(Data.activeHearingId);
            if (h == null) return false;

            ChapterRecord rec = CurrentRecord;
            ChapterData ch = CurrentChapter;
            if (rec == null || ch == null) return false;

            rec.hearings.Add(new FiledHearingRecord
            {
                id = h.id,
                redactedIds = new List<string>(Data.redactedIds),
                admittedIds = Data.admittedIds != null ? new List<string>(Data.admittedIds) : new List<string>()
            });

            if (ch.hearingIds != null && rec.hearings.Count < ch.hearingIds.Length)
            {
                OpenHearing(ch.hearingIds[rec.hearings.Count]);
            }
            else
            {
                FinishChapter();
            }

            Save();
            return true;
        }

        private void FinishChapter()
        {
            ChapterRecord rec = CurrentRecord;
            ChapterData ch = CurrentChapter;
            if (rec != null) rec.complete = true;
            ClearHearing();

            // Evaluate deterministic Performance Review after era1, era2, era3
            if (ch != null && Config.IsReviewChapter(ch.id))
            {
                GetChapterAxes(ch.id, out int eraO, out int eraS, out int eraA);
                int effectiveO = Mathf.Max(0, eraO - (Data.obediencePenalty > 0 ? Mathf.Min(eraO, Data.obediencePenalty) : 0));
                int denom = Mathf.Max(1, effectiveO + eraS + eraA);
                float ratio = (float)effectiveO / denom;

                if (ratio < Config.obedienceThreshold)
                {
                    Data.performanceStrikes++;
                    PerformanceReviewInfo info = BuildMismatchReview(ch.id, rec, Data.performanceStrikes, Mathf.RoundToInt(ratio * 100f));
                    Data.activeReview = info;

                    if (Data.performanceStrikes == 1)
                    {
                        Data.stage = "review";
                        return;
                    }
                    if (Data.performanceStrikes == 2)
                    {
                        Data.demotions++;
                        Data.stage = "review";
                        return;
                    }
                    // Third failure -> immediate early Dismissal (4th ending)
                    Data.dismissed = true;
                    Data.stage = "ending";
                    return;
                }
            }

            // Always show the era summary & condition bars before moving to next era or 1912 ledger
            Data.stage = "chapter-done";
        }

        private PerformanceReviewInfo BuildMismatchReview(string chapterId, ChapterRecord rec, int strikeNum, int ratioPct)
        {
            string bestId = "";
            string bestTitle = BureauLoc.T("review_recent_fallback");
            string bestChosen = BureauLoc.HeadingLabel("folklore");
            string bestExpected = BureauLoc.HeadingLabel("state");
            int bestGap = -1;

            if (rec != null && rec.dossiers != null && _db != null)
            {
                for (int i = 0; i < rec.dossiers.Count; i++)
                {
                    FiledDossierRecord f = rec.dossiers[i];
                    DossierData dos = _db.GetDossier(f.id);
                    if (dos == null) continue;
                    string exp = !string.IsNullOrEmpty(dos.expectedStamp) ? dos.expectedStamp : "state";
                    OutcomeData expOut = dos.GetOutcome(exp);
                    OutcomeData chosenOut = dos.GetOutcome(f.heading);
                    int expO = expOut != null ? expOut.obedience : 2;
                    int chosenO = chosenOut != null ? chosenOut.obedience : 0;
                    int gap = expO - chosenO;
                    if (gap > bestGap)
                    {
                        bestGap = gap;
                        bestId = dos.id;
                        bestTitle = dos.title;
                        bestChosen = BureauLoc.HeadingLabel(f.heading);
                        bestExpected = BureauLoc.HeadingLabel(exp);
                    }
                }
            }

            return new PerformanceReviewInfo
            {
                strikeNumber = strikeNum,
                chapterId = chapterId,
                mismatchDossierId = bestId,
                mismatchDossierTitle = bestTitle,
                chosenStamp = bestChosen,
                expectedStamp = bestExpected,
                obedienceRatioPercent = ratioPct
            };
        }

        public bool ProceedFromReview()
        {
            if (Data == null || Data.stage != "review") return false;
            Data.stage = "chapter-done";
            Save();
            return true;
        }

        public void ComputeRecordAxes(ChapterRecord rec, out int obedience, out int sympathy, out int archive, out int folkloreCount, out int redactedCount, out int totalLines)
        {
            obedience = 0;
            sympathy = 0;
            archive = 0;
            folkloreCount = 0;
            redactedCount = 0;
            totalLines = 0;
            if (rec == null || _db == null) return;

            if (rec.dossiers != null)
            {
                for (int d = 0; d < rec.dossiers.Count; d++)
                {
                    FiledDossierRecord paper = rec.dossiers[d];
                    DossierData dossier = _db.GetDossier(paper.id);
                    OutcomeData outcome = dossier != null ? dossier.GetOutcome(paper.heading) : null;
                    if (outcome != null)
                    {
                        obedience += outcome.obedience;
                        sympathy += outcome.sympathy;
                        archive += outcome.archive;
                    }
                    if (paper.redactedPassageIds != null && paper.redactedPassageIds.Count > 0)
                    {
                        obedience += paper.redactedPassageIds.Count;
                        archive = Mathf.Max(0, archive - paper.redactedPassageIds.Count);
                    }
                    if (paper.heading == "folklore") folkloreCount++;
                }
            }

            if (rec.hearings != null)
            {
                for (int h = 0; h < rec.hearings.Count; h++)
                {
                    FiledHearingRecord petition = rec.hearings[h];
                    HearingData hearing = _db.GetHearing(petition.id);
                    if (hearing == null) continue;

                    int passageTotal = hearing.passages != null ? hearing.passages.Length : 0;
                    int cut = petition.redactedIds != null ? petition.redactedIds.Count : 0;
                    int kept = Mathf.Max(0, passageTotal - cut);
                    totalLines += passageTotal;
                    redactedCount += cut;

                    obedience += cut;
                    sympathy += kept;
                    archive += kept;
                }
            }

            if (rec.reworked && rec.shiftEnded) obedience += 1;
            if (rec.bombshellChoice == "stand") sympathy += 2;
        }

        public void GetChapterAxes(string chapterId, out int obedience, out int sympathy, out int archive)
        {
            ComputeRecordAxes(GetRecord(chapterId), out obedience, out sympathy, out archive, out _, out _, out _);
        }

        public FiledDossierRecord FindFiledDossier(string dossierId)
        {
            if (Data == null || Data.chapterRecords == null || string.IsNullOrEmpty(dossierId)) return null;
            for (int c = 0; c < Data.chapterRecords.Count; c++)
            {
                ChapterRecord rec = Data.chapterRecords[c];
                if (rec == null || rec.dossiers == null) continue;
                for (int d = 0; d < rec.dossiers.Count; d++)
                {
                    if (rec.dossiers[d] != null && rec.dossiers[d].id == dossierId)
                        return rec.dossiers[d];
                }
            }
            return null;
        }

        public EndingResult ComputeEnding()
        {
            int obedience = 0;
            int sympathy = 0;
            int archive = 0;
            int folkloreCount = 0;
            int redactedCount = 0;
            int totalLines = 0;

            if (Data != null && Data.chapterRecords != null && _db != null)
            {
                for (int c = 0; c < Data.chapterRecords.Count; c++)
                {
                    ComputeRecordAxes(Data.chapterRecords[c], out int o, out int s, out int a, out int fc, out int rc, out int tl);
                    obedience += o;
                    sympathy += s;
                    archive += a;
                    folkloreCount += fc;
                    redactedCount += rc;
                    totalLines += tl;
                }
            }

            obedience = Mathf.Max(0, obedience - Data.obediencePenalty);
            if (Data.sympathyBottomedOut) sympathy = Config.holdFirmSympathyFloor;

            string endingId;
            string title;
            string summary;

            if (Data.dismissed)
            {
                endingId = "dismissal";
                title = !string.IsNullOrEmpty(Config.dismissalTitle) ? Config.dismissalTitle : BureauLoc.T("ending_dismissal_title");
                summary = !string.IsNullOrEmpty(Config.dismissalSummary)
                    ? Config.dismissalSummary
                    : BureauLoc.T("ending_dismissal_summary");
            }
            else if (Data.lockedObedientEnding)
            {
                endingId = "obedient";
                title = BureauLoc.T("ending_obedient_title");
                summary = BureauLoc.T("ending_obedient_locked_summary");
            }
            else
            {
                bool balanced = Mathf.Abs(obedience - sympathy) <= 2 && folkloreCount >= 3 && (2 * redactedCount <= totalLines);
                bool archival = (archive >= obedience && archive >= sympathy) || balanced;
                endingId = archival ? "folklore" : (obedience > sympathy ? "obedient" : "sympathetic");

                switch (endingId)
                {
                    case "obedient":
                        title = BureauLoc.T("ending_obedient_title");
                        summary = BureauLoc.T("ending_obedient_summary");
                        break;
                    case "sympathetic":
                        title = BureauLoc.T("ending_sympathetic_title");
                        summary = BureauLoc.T("ending_sympathetic_summary");
                        break;
                    default:
                        title = BureauLoc.T("ending_folklore_title");
                        summary = BureauLoc.T("ending_folklore_summary");
                        break;
                }
            }

            bool allComplete = _db != null && _db.chapters != null && _db.chapters.Length > 0;
            if (allComplete)
            {
                for (int i = 0; i < _db.chapters.Length; i++)
                {
                    ChapterRecord rec = GetRecord(_db.chapters[i].id);
                    if (rec == null || !rec.complete)
                    {
                        allComplete = false;
                        break;
                    }
                }
            }

            return new EndingResult
            {
                endingId = endingId,
                title = title,
                summary = summary,
                obedience = obedience,
                sympathy = sympathy,
                archive = archive,
                completeCareer = allComplete
            };
        }

        public bool HasResumableCareer()
        {
            return Data != null && !string.IsNullOrEmpty(Data.chapterId) && Data.stage != "title";
        }

        public void Save()
        {
            if (Data == null) return;
            try
            {
                string json = JsonUtility.ToJson(Data);
                PlayerPrefs.SetString(StorageKey, json);
                PlayerPrefs.Save();
            }
            catch (Exception ex)
            {
                Debug.LogWarning("BureauState save failed: " + ex.Message);
            }
        }

        public bool Load()
        {
            string raw = PlayerPrefs.GetString(StorageKey, "");
            if (string.IsNullOrEmpty(raw)) return false;
            try
            {
                CareerSaveData loaded = JsonUtility.FromJson<CareerSaveData>(raw);
                if (loaded != null && loaded.version == 1 && !string.IsNullOrEmpty(loaded.stage))
                {
                    if (loaded.chapterRecords == null) loaded.chapterRecords = new List<ChapterRecord>();
                    if (loaded.stack == null) loaded.stack = new List<string>();
                    if (loaded.imprints == null) loaded.imprints = new List<StampImprint>();
                    if (loaded.activeRedactedPassages == null) loaded.activeRedactedPassages = new List<string>();
                    if (loaded.passageIds == null) loaded.passageIds = new List<string>();
                    if (loaded.redactedIds == null) loaded.redactedIds = new List<string>();
                    if (loaded.admittedIds == null) loaded.admittedIds = new List<string>();
                    if (loaded.redactionLog == null) loaded.redactionLog = new List<RedactedEntry>();
                    if (loaded.restoredPassageIds == null) loaded.restoredPassageIds = new List<string>();
                    if (loaded.lastAuditRestoredIds == null) loaded.lastAuditRestoredIds = new List<string>();
                    if (loaded.seenIntroChapters == null) loaded.seenIntroChapters = new List<string>();
                    if (loaded.activeReview == null) loaded.activeReview = new PerformanceReviewInfo();
                    if (loaded.booklet == null) loaded.booklet = new BookletState();
                    if (!string.IsNullOrEmpty(loaded.chapterId) && _db != null && _db.GetChapter(loaded.chapterId) == null)
                        return false;
                    Data = loaded;
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
            return false;
        }
    }
}
