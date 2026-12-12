using System;

namespace GhostGodGo
{
    [Serializable] public class Station { public string label, action, art; public int[] bounds, foot; }
    [Serializable] public class Foldout { public Station[] tiles; }
    [Serializable] public class CaseFile
    {
        public string id, title, place, date, prompt, account, extra, outcome, source;
        public Leaf[] pages;
        public Stamp[] choices;
        public Annotation[] annotations;
        public Supplement supplement;
    }
    [Serializable] public class Leaf
    {
        public string label, title, text, source, url, art, alt, credit, collection, license, licenseLabel;
    }
    [Serializable] public class Stamp { public string id, label, entry, omission; public int[] delta; }
    [Serializable] public class Annotation { public string label, text; public int page; }
    [Serializable] public class Supplement
    {
        public string label, title, text, source, url, question;
        public CrossReference[] options;
    }
    [Serializable] public class CrossReference { public string label, entry; }
    [Serializable] public class DeskState
    {
        public int version = 1;
        public string caseId = "sogoro";
        public string[] names;
        public string phase;
        public int face, position, leaf, stamp = -1, annotation = -1, supplement = -1;
        public bool reopened;

        public int Reader => names.Length > 1 ? 1 : 0;
        public int Indexer => names.Length > 2 ? 2 : Reader;
        public int Binder => names.Length > 3 ? 3 : Indexer;

        public bool Usable(CaseFile file)
        {
            if (version != 1 || caseId != file.id || names == null || names.Length < 1 || names.Length > 4
                || Array.Exists(names, String.IsNullOrWhiteSpace) || face < 0 || face > 6
                || position < 0 || position > 7 || leaf < 0 || leaf >= file.pages.Length
                || stamp < -1 || stamp >= file.choices.Length || annotation < -1 || annotation >= file.annotations.Length
                || supplement < -1 || supplement >= file.supplement.options.Length) return false;
            bool clean = stamp < 0 && annotation < 0 && supplement < 0 && !reopened;
            if (phase == "Board") return face == 0 && position == 0 && clean;
            if (face == 0 || position != face) return false;
            switch (phase)
            {
                case "Landed": case "Evidence": case "Classify": return clean;
                case "Report": case "Review": return stamp >= 0 && !reopened && annotation < 0 && supplement < 0;
                case "Reopen": case "Annotate": return stamp >= 0 && reopened && annotation < 0 && supplement < 0;
                case "Supplement": return stamp >= 0 && reopened && annotation >= 0 && supplement < 0;
                case "Ledger": return stamp >= 0 && reopened && annotation >= 0 && supplement >= 0;
                default: return false;
            }
        }
    }
}
