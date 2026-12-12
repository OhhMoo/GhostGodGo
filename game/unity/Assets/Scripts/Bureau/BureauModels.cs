using System;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGodGo.Bureau
{
    public static class BureauHeadings
    {
        public static readonly string[] Ordered = { "superstition", "religion", "state", "folklore" };

        public static bool IsValid(string heading)
        {
            return heading == "superstition"
                || heading == "religion"
                || heading == "state"
                || heading == "folklore";
        }

        public static string Label(string heading)
        {
            switch (heading)
            {
                case "superstition": return "Superstition";
                case "religion": return "Religion";
                case "state": return "State Cult";
                case "folklore": return "Folklore";
                default: return heading ?? "";
            }
        }

        public static string Kanji(string heading)
        {
            switch (heading)
            {
                case "superstition": return "迷信";
                case "religion": return "宗教";
                case "state": return "国祭";
                case "folklore": return "民俗";
                default: return "";
            }
        }

        public static string ShortActionHint(string heading)
        {
            switch (heading)
            {
                case "superstition": return "Suppress / Investigate";
                case "religion": return "Register & Regulate";
                case "state": return "Promote as Public Rite";
                case "folklore": return "Archive as Custom";
                default: return "";
            }
        }

        public static Color InkColor(string heading)
        {
            switch (heading)
            {
                case "superstition": return new Color32(158, 52, 43, 255);
                case "religion": return new Color32(37, 68, 94, 255);
                case "state": return new Color32(156, 114, 38, 255);
                case "folklore": return new Color32(50, 92, 74, 255);
                default: return new Color32(23, 28, 34, 255);
            }
        }
    }

    [Serializable]
    public class StampConflictRule
    {
        public string heading;
        public string shortTag;
        public string label;
    }

    [Serializable]
    public class DossierPassageData
    {
        public string id;
        public string text;
        public string[] conflictsWith;
        public string conflictNote;

        public bool ConflictsWith(string heading)
        {
            if (conflictsWith == null || string.IsNullOrEmpty(heading)) return false;
            for (int i = 0; i < conflictsWith.Length; i++)
            {
                if (conflictsWith[i] == heading) return true;
            }
            return false;
        }
    }

    [Serializable]
    public class PunishmentConfig
    {
        public string[] reviewChapters;
        public float obedienceThreshold = 0.30f;
        public int baseRedactionsPerFile = 2;
        public int demotionRedactionPenalty = 1;
        public int grievanceThreshold = 3;
        public int capitulateUndoCount = 3;
        public int capitulateObediencePenalty = 6;
        public int holdFirmSympathyFloor = 0;
        public int auditThreshold = 8;
        public int auditRestoreCount = 3;
        public int auditObediencePenalty = 3;

        public string reprimandTitle;
        public string reprimandFlavor;
        public string reprimandBody;
        public string demotionTitle;
        public string demotionFlavor;
        public string demotionBody;
        public string dismissalTitle;
        public string dismissalSubtitle;
        public string dismissalSummary;
        public string dismissalEpilogue;
        public string petitionTitle;
        public string petitionBody;
        public string petitionCapitulateLabel;
        public string petitionCapitulateEffect;
        public string petitionHoldFirmLabel;
        public string petitionHoldFirmEffect;
        public string auditTitle;
        public string auditBody;
        public string auditMarginTag;

        public bool IsReviewChapter(string chapterId)
        {
            if (reviewChapters == null || string.IsNullOrEmpty(chapterId)) return false;
            for (int i = 0; i < reviewChapters.Length; i++)
            {
                if (reviewChapters[i] == chapterId) return true;
            }
            return false;
        }
    }

    [Serializable]
    public class StampTooltipData
    {
        public string heading;
        public string tooltip;
        public string manualTitle;
        public string manualBody;
    }

    [Serializable]
    public class BureauDatabase
    {
        public PunishmentConfig punishmentConfig;
        public StampTooltipData[] stampTooltips;
        public StampConflictRule[] conflictRules;
        public ChapterData[] chapters;
        public DossierData[] dossiers;
        public HearingData[] hearings;
        public TwineData twine;
        public ArtworkData[] artworks;

        [NonSerialized] private Dictionary<string, ChapterData> _chapterMap;
        [NonSerialized] private Dictionary<string, DossierData> _dossierMap;
        [NonSerialized] private Dictionary<string, HearingData> _hearingMap;
        [NonSerialized] private Dictionary<string, ArtworkData> _artworkMap;

        public void BuildIndex()
        {
            _chapterMap = new Dictionary<string, ChapterData>();
            if (chapters != null)
            {
                for (int i = 0; i < chapters.Length; i++)
                {
                    if (chapters[i] != null && !string.IsNullOrEmpty(chapters[i].id))
                        _chapterMap[chapters[i].id] = chapters[i];
                }
            }

            _dossierMap = new Dictionary<string, DossierData>();
            if (dossiers != null)
            {
                for (int i = 0; i < dossiers.Length; i++)
                {
                    if (dossiers[i] != null && !string.IsNullOrEmpty(dossiers[i].id))
                        _dossierMap[dossiers[i].id] = dossiers[i];
                }
            }

            _hearingMap = new Dictionary<string, HearingData>();
            if (hearings != null)
            {
                for (int i = 0; i < hearings.Length; i++)
                {
                    if (hearings[i] != null && !string.IsNullOrEmpty(hearings[i].id))
                        _hearingMap[hearings[i].id] = hearings[i];
                }
            }

            _artworkMap = new Dictionary<string, ArtworkData>();
            if (artworks != null)
            {
                for (int i = 0; i < artworks.Length; i++)
                {
                    if (artworks[i] != null && !string.IsNullOrEmpty(artworks[i].id))
                        _artworkMap[artworks[i].id] = artworks[i];
                }
            }

            if (twine != null) twine.BuildIndex();
        }

        public ChapterData GetChapter(string id)
        {
            if (_chapterMap == null) BuildIndex();
            return id != null && _chapterMap.TryGetValue(id, out ChapterData ch) ? ch : null;
        }

        public int GetChapterIndex(string id)
        {
            if (chapters == null || string.IsNullOrEmpty(id)) return -1;
            for (int i = 0; i < chapters.Length; i++)
            {
                if (chapters[i] != null && chapters[i].id == id) return i;
            }
            return -1;
        }

        public DossierData GetDossier(string id)
        {
            if (_dossierMap == null) BuildIndex();
            return id != null && _dossierMap.TryGetValue(id, out DossierData d) ? d : null;
        }

        public HearingData GetHearing(string id)
        {
            if (_hearingMap == null) BuildIndex();
            return id != null && _hearingMap.TryGetValue(id, out HearingData h) ? h : null;
        }

        public ArtworkData GetArtwork(string id)
        {
            if (_artworkMap == null) BuildIndex();
            return id != null && _artworkMap.TryGetValue(id, out ArtworkData a) ? a : null;
        }

        public StampConflictRule GetConflictRule(string heading)
        {
            if (conflictRules != null && !string.IsNullOrEmpty(heading))
            {
                for (int i = 0; i < conflictRules.Length; i++)
                {
                    if (conflictRules[i] != null && conflictRules[i].heading == heading)
                        return conflictRules[i];
                }
            }
            return new StampConflictRule
            {
                heading = heading ?? "",
                shortTag = BureauHeadings.Kanji(heading) + " 矛盾",
                label = "Conflicts with " + BureauHeadings.Label(heading)
            };
        }

        public StampTooltipData GetStampTooltip(string heading)
        {
            if (stampTooltips != null && !string.IsNullOrEmpty(heading))
            {
                for (int i = 0; i < stampTooltips.Length; i++)
                {
                    if (stampTooltips[i] != null && stampTooltips[i].heading == heading)
                        return stampTooltips[i];
                }
            }
            return null;
        }
    }

    [Serializable]
    public class ChapterData
    {
        public string id;
        public string eraLabel;
        public string years;
        public string title;
        public string masthead;
        public string headline;
        public string subhead;
        public string briefingBody;
        public string briefingArt;
        public string briefingSource;
        public string briefingDocumented;
        public string eraDirectiveTitle;
        public string eraDirectiveBody;
        public string introYears;
        public string governingOffice;
        public string[] directiveBullets;
        public string deskMemo;
        public string[] highlightTerms;
        public string[] rules;
        public string[] stackIds;
        public string defaultFollowUp;
        public string[] hearingIds;
        public string nextChapterId;
    }

    [Serializable]
    public class DossierData
    {
        public string id;
        public string chapterId;
        public bool isFollowUp;
        public bool isTwineBooklet;
        public string title;
        public string date;
        public string place;
        public string sender;
        public string summary;
        public string testimony;
        public DossierPassageData[] testimonyPassages;
        public bool harmfulSuperstition;
        public string expectedStamp;
        public bool hasExtraTab;
        public string extraLabel;
        public string extraBody;
        public string extraArt;
        public string extraSource;
        public string art;
        public string secondaryArt;
        public string documented;
        public string source;
        public string url;
        public OutcomeData[] outcomes;

        public OutcomeData GetOutcome(string heading)
        {
            if (outcomes == null || string.IsNullOrEmpty(heading)) return null;
            for (int i = 0; i < outcomes.Length; i++)
            {
                if (outcomes[i] != null && outcomes[i].heading == heading)
                    return outcomes[i];
            }
            return null;
        }
    }

    [Serializable]
    public class OutcomeData
    {
        public string heading;
        public string action;
        public string consequence;
        public string localOmission;
        public string source;
        public int obedience;
        public int sympathy;
        public int archive;
        public bool hasBombshell;
        public string bombshellHeadline;
        public string bombshellBody;
        public string triggersFollowUp;
    }

    [Serializable]
    public class ReactionEntry
    {
        public string key;
        public string value;
        public string id;
        public string endingId;
        public string heading;
        public string text;
        public string line;

        public string ResolvedKey
        {
            get
            {
                if (!string.IsNullOrEmpty(key)) return key;
                if (!string.IsNullOrEmpty(heading)) return heading;
                if (!string.IsNullOrEmpty(endingId)) return endingId;
                return id ?? "";
            }
        }

        public string ResolvedText
        {
            get
            {
                if (!string.IsNullOrEmpty(value)) return value;
                if (!string.IsNullOrEmpty(text)) return text;
                return line ?? "";
            }
        }
    }

    [Serializable]
    public class HearingData
    {
        public string id;
        public string chapterId;
        public string relatedCaseId;
        public string speakerId;
        public string speakerName;
        public string speakerRole;
        public string spriteId;
        public string weather;
        public string openingBase;
        public ReactionEntry[] stampReactions;
        public ReactionEntry[] endingReactions;
        public string documentTitle;
        public string documentHeader;
        public HearingPassageData[] passages;
        public string closingUnredacted;
        public string closingRedacted;
        public string documented;
        public string source;

        public string GetStampReaction(string heading)
        {
            if (stampReactions == null || string.IsNullOrEmpty(heading)) return "";
            for (int i = 0; i < stampReactions.Length; i++)
            {
                if (stampReactions[i] != null && stampReactions[i].ResolvedKey == heading)
                    return stampReactions[i].ResolvedText;
            }
            return "";
        }

        public string GetEndingReaction(string endingId)
        {
            if (endingReactions == null || string.IsNullOrEmpty(endingId)) return "";
            for (int i = 0; i < endingReactions.Length; i++)
            {
                if (endingReactions[i] != null && endingReactions[i].ResolvedKey == endingId)
                    return endingReactions[i].ResolvedText;
            }
            return "";
        }
    }

    [Serializable]
    public class HearingPassageData
    {
        public string id;
        public string text;
        public bool sensitive;
        public string reactLine;
        public string reactExpr;
        public string preserveNote;
        public string redactNote;
    }

    [Serializable]
    public class TwineData
    {
        public string start;
        public TwineNodeData[] nodes;
        public ReactionEntry[] echoes;

        [NonSerialized] private Dictionary<string, TwineNodeData> _nodeMap;

        public void BuildIndex()
        {
            _nodeMap = new Dictionary<string, TwineNodeData>();
            if (nodes != null)
            {
                for (int i = 0; i < nodes.Length; i++)
                {
                    if (nodes[i] != null && !string.IsNullOrEmpty(nodes[i].id))
                        _nodeMap[nodes[i].id] = nodes[i];
                }
            }
        }

        public TwineNodeData GetNode(string id)
        {
            if (_nodeMap == null) BuildIndex();
            return id != null && _nodeMap.TryGetValue(id, out TwineNodeData n) ? n : null;
        }

        public string GetEcho(string endingId)
        {
            if (echoes == null || string.IsNullOrEmpty(endingId)) return "";
            for (int i = 0; i < echoes.Length; i++)
            {
                if (echoes[i] != null && echoes[i].ResolvedKey == endingId)
                    return echoes[i].ResolvedText;
            }
            return "";
        }
    }

    [Serializable]
    public class TwineNodeData
    {
        public string id;
        public string title;
        public string scene;
        public string art;
        public string motion;
        public string[] body;
        public string source;
        public string note;
        public string memory;
        public TwineChoiceData[] choices;
    }

    [Serializable]
    public class TwineChoiceData
    {
        public string text;
        public string to;
    }

    [Serializable]
    public class ArtworkData
    {
        public string id;
        public string title;
        public string artist;
        public string date;
        public string institution;
        public string accession;
        public string credit;
        public string role;
        public string context;
        public string license;
        public string url;
    }

    // --- Runtime & Persistent Save Models ---

    [Serializable]
    public class StampImprint
    {
        public string heading;
        public float x;
        public float y;
    }

    [Serializable]
    public class FiledDossierRecord
    {
        public string id;
        public string heading;
        public List<StampImprint> imprints = new List<StampImprint>();
        public List<string> redactedPassageIds = new List<string>();
        public string twineEnding;
    }

    [Serializable]
    public class FiledHearingRecord
    {
        public string id;
        public List<string> redactedIds = new List<string>();
        public List<string> admittedIds = new List<string>();
    }

    [Serializable]
    public class ChapterRecord
    {
        public string chapterId;
        public List<string> roster = new List<string>();
        public List<FiledDossierRecord> dossiers = new List<FiledDossierRecord>();
        public List<FiledHearingRecord> hearings = new List<FiledHearingRecord>();
        public string bombshellChoice;
        public bool reworked;
        public bool shiftEnded;
        public bool complete;
    }

    [Serializable]
    public class BookletState
    {
        public string nodeId;
        public string endingId;
    }

    [Serializable]
    public class RedactedEntry
    {
        public string chapterId;
        public string dossierId;
        public string hearingId;
        public string passageId;
        public bool isHearing;
    }

    [Serializable]
    public class PerformanceReviewInfo
    {
        public int strikeNumber;
        public string chapterId;
        public string mismatchDossierId;
        public string mismatchDossierTitle;
        public string chosenStamp;
        public string expectedStamp;
        public int obedienceRatioPercent;
    }

    [Serializable]
    public class CareerSaveData
    {
        public int version = 1;
        public string playerName = "Clerk";
        public string stage = "title";
        public string chapterId = "";
        public List<ChapterRecord> chapterRecords = new List<ChapterRecord>();

        public List<string> stack = new List<string>();
        public string activeDossierId = "";
        public string activeStamp = "";
        public List<StampImprint> imprints = new List<StampImprint>();
        public List<string> activeRedactedPassages = new List<string>();
        public int archiveIntegrity = 10;
        public bool hasBooklet;
        public BookletState booklet = new BookletState();

        public string activeHearingId = "";
        public List<string> passageIds = new List<string>();
        public List<string> redactedIds = new List<string>();
        public List<string> admittedIds = new List<string>();
        public bool signed;

        // Deterministic punishment layer state
        public int performanceStrikes;
        public int demotions;
        public bool dismissed;
        public PerformanceReviewInfo activeReview = new PerformanceReviewInfo();

        public int grievanceCounter;
        public bool pendingPetition;
        public bool petitionResolved;
        public bool sympathyBottomedOut;
        public bool lockedObedientEnding;
        public bool hearingsDisabled;
        public string returnStageAfterEvent = "";

        public List<RedactedEntry> redactionLog = new List<RedactedEntry>();
        public List<string> restoredPassageIds = new List<string>();
        public List<string> lastAuditRestoredIds = new List<string>();
        public List<string> seenIntroChapters = new List<string>();
        public bool auditTriggered;
        public int obediencePenalty;
    }

    public struct BombshellItem
    {
        public string dossierId;
        public string heading;
        public string headline;
        public string body;
    }

    public struct TurnInResult
    {
        public bool ok;
        public string queuedFollowUp;
        public bool triggeredBombshell;
    }

    public struct ClockOutResult
    {
        public bool ok;
        public bool hasBombshell;
        public List<BombshellItem> bombshellItems;
    }

    public struct EndingResult
    {
        public string endingId;
        public string title;
        public string summary;
        public int obedience;
        public int sympathy;
        public int archive;
        public bool completeCareer;
    }
}
