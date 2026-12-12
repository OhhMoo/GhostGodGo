using System;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGodGo.Bureau
{
    public static class BureauLoc
    {
        public const string PrefKey = "GhostGodGo.BureauDesk.Language";

        public static string Current { get; private set; } = "en";

        public static bool IsCjk => Current == "zh" || Current == "ja";

        public static void LoadSaved()
        {
            string saved = PlayerPrefs.GetString(PrefKey, "en");
            Current = NormalizeCode(saved);
        }

        public static void SetLanguage(string code)
        {
            string normalized = NormalizeCode(code);
            Current = normalized;
            PlayerPrefs.SetString(PrefKey, normalized);
            PlayerPrefs.Save();
        }

        private static string NormalizeCode(string code)
        {
            if (code == "zh" || code == "ja" || code == "en") return code;
            return "en";
        }

        public static string DataResourcePath()
        {
            switch (Current)
            {
                case "zh": return "Data/BureauData_zh";
                case "ja": return "Data/BureauData_ja";
                default: return "Data/BureauData";
            }
        }

        public static string HeadingLabel(string heading)
        {
            switch (Current)
            {
                case "zh":
                    switch (heading)
                    {
                        case "superstition": return "迷信";
                        case "religion": return "宗教";
                        case "state": return "国家祭祀";
                        case "folklore": return "民俗";
                        default: return heading ?? "";
                    }
                case "ja":
                    switch (heading)
                    {
                        case "superstition": return "迷信";
                        case "religion": return "宗教";
                        case "state": return "国祭";
                        case "folklore": return "民俗";
                        default: return heading ?? "";
                    }
                default:
                    switch (heading)
                    {
                        case "superstition": return "Superstition";
                        case "religion": return "Religion";
                        case "state": return "State Cult";
                        case "folklore": return "Folklore";
                        default: return heading ?? "";
                    }
            }
        }

        public static string HeadingBadge(string heading)
        {
            switch (Current)
            {
                case "zh": return HeadingLabel(heading);
                case "ja": return HeadingLabel(heading);
                default:
                    switch (heading)
                    {
                        case "superstition": return "迷信 Superstition";
                        case "religion": return "宗教 Religion";
                        case "state": return "国祭 State Cult";
                        case "folklore": return "民俗 Folklore";
                        default: return heading ?? "";
                    }
            }
        }

        public static string ShortActionHint(string heading)
        {
            switch (Current)
            {
                case "zh":
                    switch (heading)
                    {
                        case "superstition": return "取缔与调查";
                        case "religion": return "登记与管辖";
                        case "state": return "列为国家公祭";
                        case "folklore": return "作为民俗归档";
                        default: return "";
                    }
                case "ja":
                    switch (heading)
                    {
                        case "superstition": return "取締・調査";
                        case "religion": return "登録・管轄";
                        case "state": return "公祭として振興";
                        case "folklore": return "民俗として記録";
                        default: return "";
                    }
                default:
                    switch (heading)
                    {
                        case "superstition": return "Suppress / Investigate";
                        case "religion": return "Register & Regulate";
                        case "state": return "Promote as Public Rite";
                        case "folklore": return "Archive as Custom";
                        default: return "";
                    }
            }
        }

        public static string T(string key)
        {
            if (string.IsNullOrEmpty(key)) return "";
            Dictionary<string, string> table = GetTable(Current);
            if (table.TryGetValue(key, out string val)) return val;
            if (Current != "en" && _en.TryGetValue(key, out string fallback)) return fallback;
            return key;
        }

        public static string Tf(string key, params object[] args)
        {
            string fmt = T(key);
            if (args == null || args.Length == 0) return fmt;
            try
            {
                return string.Format(fmt, args);
            }
            catch (FormatException)
            {
                return fmt;
            }
        }

        private static Dictionary<string, string> GetTable(string lang)
        {
            switch (lang)
            {
                case "zh": return _zh;
                case "ja": return _ja;
                default: return _en;
            }
        }

        private static readonly Dictionary<string, string> _en = new Dictionary<string, string>
        {
            // Errors
            ["err_title"] = "BUREAU ARCHIVE DATA ERROR",
            ["err_missing"] = "Missing Resources/Data/BureauData.json. Run the data sync tool to populate bureau dossiers.",
            ["err_parse"] = "Failed to parse BureauData.json: {0}",

            // Cold-Open Intro Brief
            ["intro_header"] = "BUREAU APPOINTMENT · OFFICIAL BRIEF",
            ["intro_subtitle"] = "GHOST GOD GO · MEIJI 1869–1912",
            ["intro_script"] =
                "TOKYO PREFECTURE · MONSTER AFFAIRS BUREAU (FICTIONAL OFFICE)\n" +
                "DATE: MEIJI ERA, 1869–1912\n\n" +
                "APPOINTMENT: You are the new junior clerk at the Bureau Desk.\n\n" +
                "Reports of gods, ghosts, shrine petitions, fox possessions, and woodblock monsters all land on your blotter. As Meiji law changes around you, you have to stamp each file SUPERSTITION, RELIGION, STATE CULT, or FOLKLORE.\n\n" +
                "Call a fierce deity a ghost, or promote a trickster as a state rite, and see what comes back to your desk.",
            ["intro_hint_done"] = "Press Enter or click to open Bureau's Log.",
            ["intro_hint_typing"] = "Typing brief… click Skip or press Enter.",
            ["intro_btn_enter"] = "Enter Bureau's Log ->",
            ["intro_btn_skip"] = "Skip Typing ->",

            // Main Menu
            ["menu_kicker"] = "bureau's log",
            ["menu_title"] = "GHOST GOD GO",
            ["menu_subtitle"] = "THE BUREAU DESK · 1869–1912",
            ["menu_continue"] = "Continue",
            ["menu_story"] = "Story",
            ["menu_chapters"] = "Chapter Select",
            ["menu_colophon"] = "Colophon",
            ["menu_sound_on"] = "Sound: On",
            ["menu_sound_off"] = "Sound: Off",
            ["menu_quit"] = "Quit",
            ["menu_quit_toast"] = "Close window to exit.",
            ["menu_footer"] = "HIST 169 · Fictional Meiji Bureau Framing",
            ["lang_label"] = "Language / 语言 / 言語",

            // Chapter Select
            ["chap_header"] = "CHAPTER SELECT · MEIJI LEGAL REGIMES",
            ["chap_filed"] = "FILED",
            ["chap_replay"] = "Replay",
            ["chap_begin"] = "Begin",
            ["btn_back"] = "<- Back",

            // Colophon
            ["colophon_header"] = "COLOPHON, SOURCES & DESIGN CREDITS",
            ["colophon_sec_designer"] = "Designer & Acknowledgements",
            ["colophon_body_designer"] =
                "Designed by Michael Yao (HIST 169 Final Project).\n" +
                "With sincere acknowledgements to Pomona College and Harvey Mudd College for supporting this course and historical game project.",
            ["colophon_sec_argument"] = "Historical Argument & Framing",
            ["colophon_body_argument"] =
                "Ghost God Go: The Bureau Desk (HIST 169 Final Project) looks at how Meiji officials sorted reported practices into Superstition, Religion, State Cult, or Folklore as the law changed from 1869 to 1912. The Monster Affairs Bureau, Chief Nakamura, and desk hearings are fictional framing inspired by Shō Aimoto's Kemono Jihen and UT Austin JapanLab's The Censor's Desk. Every case, date, and edict comes from cited scholarship.",
            ["colophon_sec_sources"] = "Core Scholarship & Primary Sources",
            ["colophon_body_sources"] =
                "• Jason Ānanda Josephson, The Invention of Religion in Japan (2012), ch. 6; and JJRS 33.1 (2006).\n" +
                "• James Edward Ketelaar, Of Heretics and Martyrs in Meiji Japan (1990), ch. 2.\n" +
                "• Duncan Ryūken Williams, The Other Side of Zen (2005), ch. 4 (Dōryō Daigongen).\n" +
                "• Michael Dylan Foster, Pandemonium and Parade (2009), chs. 2–3 (Sekien & Inoue Enryō).\n" +
                "• Anne Walthall, \"The Sakura Sogoro Story,\" Peasant Uprisings in Japan (1991).\n" +
                "• Yanagita Kunio, Tōno monogatari (1910); Toriyama Sekien, Gazu hyakki yagyō (1776/1805).\n" +
                "• Home Ministry Directive Otsu no. 31 (1879); Home Ministry Order no. 16 (Sept. 29, 1908).",
            ["colophon_sec_prints"] = "Credited Public-Domain Museum Prints ({0})",

            // Sound & Settings
            ["sound_header"] = "SOUND, LANGUAGE & ACCESSIBILITY",
            ["sound_volume"] = "Master Volume: {0}%",
            ["sound_muted"] = "Audio: MUTED (Click to Unmute)",
            ["sound_enabled"] = "Audio: ENABLED (Click to Mute)",
            ["sound_motion_on"] = "Reduced Motion: ON (Instant Transitions)",
            ["sound_motion_off"] = "Reduced Motion: OFF (Animated Sprites)",

            // Briefing
            ["btn_menu"] = "Menu",
            ["btn_manual"] = "Manual",
            ["btn_close_esc"] = "Close (Esc)",
            ["manual_header"] = "BUREAU CLASSIFICATION MANUAL · 官署分類手引",
            ["manual_era_fallback"] = "CURRENT ERA DIRECTIVE",
            ["chapter_intro_directives"] = "OFFICIAL DIRECTIVES · READ BEFORE FILING",
            ["chapter_intro_memo"] = "DESK MEMORANDUM",
            ["chapter_intro_hint"] = "Click anywhere or press any key to begin shift",
            ["chapter_intro_btn"] = "Begin Shift ->",
            ["btn_inspect_note"] = "Inspect & Note",
            ["briefing_default_masthead"] = "BUREAU GAZETTE",
            ["briefing_source"] = "Source: {0}",
            ["briefing_caption_done"] = "{0} ({1}): {2}\nClick below to clock in and start your shift at the desk.",
            ["briefing_caption_typing"] = "{0} ({1}): {2}\nClick anywhere on the gazette to show the full text.",
            ["briefing_btn_clockin"] = "Clock In & Begin Shift ->",
            ["briefing_btn_skip"] = "Skip Text",

            // Desk Mode A
            ["tray_sign_file"] = "署名提出! SIGN & FILE",
            ["tray_default"] = "提出  TRAY",
            ["toast_filed_in_tray"] = "Dossier filed in the {0} tray.",
            ["toast_booklet_locked"] = "Finish reading The Hundredth Flame to the epilogue before stamping.",
            ["toast_stamp_first"] = "Stamp the dossier before placing it in the Turn-In tray.",
            ["desk_files"] = "FILES ({0})",
            ["toast_file_open_first"] = "File the open dossier before drawing the next one.",
            ["desk_clock_out"] = "退勤 OUT",
            ["desk_clock_in"] = "出勤 IN",
            ["toast_finish_remaining"] = "Finish all {0} remaining file(s) before clocking out.",
            ["desk_integrity"] = "INTEGRITY",
            ["desk_integrity_minus"] = "INTEGRITY -1",
            ["desk_grievance"] = "GRIEVANCE {0}/{1}",
            ["desk_demoted"] = "DEMOTED · {0} CUT/FILE",
            ["desk_conflict_badge"] = "証拠矛盾",
            ["desk_conflict_short"] = "矛盾",
            ["desk_empty_stack"] = "Click the FILE STACK on the left\nto draw the next case onto your blotter.",
            ["desk_empty_done"] = "All files for this shift are turned in.\nClick the TIMECARD (OUT) on the lower-left to clock out.",

            // Tutorial 6 steps
            ["tut_header"] = "ORIENTATION · STEP {0}/6",
            ["tut_step1"] = "Follow the red words on the board. Click FILES on the left to pull Doryo's case.",
            ["tut_step_conflict"] = "Highlighted lines clash with {0}. Click [Redact] (costs Integrity) or pick a stamp with no conflicts.",
            ["tut_step2"] = "Two steps file each case: stamp, then sign. Hover the stamps on the right to check for conflicts, and peek at RULES below.",
            ["tut_step3"] = "Stamp, then sign. Pick a wooden stamp on the right, and redact any highlighted lines first if you want to push past a conflict.",
            ["tut_step4"] = "No conflicts left. Click the paper to stamp {0}.",
            ["tut_step5"] = "Now click [Sign & File] (or the top tray) to turn it in. Once you sign, the file is final.",
            ["tut_step6"] = "Shift done. Click the TIMECARD (OUT) on the lower-left to read the evening return.",

            // Standard Dossier & Booklet
            ["dossier_followup"] = "CLASSIFICATION FAILURE · FOLLOW-UP",
            ["dossier_casefile"] = "CASE FILE · {0}",
            ["dossier_main_file"] = "Main File",
            ["dossier_field_note"] = "Field Note",
            ["dossier_brush_on"] = "Brush: ON",
            ["dossier_sumi_brush"] = "Sumi Brush",
            ["dossier_report_summary"] = "REPORT SUMMARY",
            ["dossier_recorded_testimony"] = "RECORDED TESTIMONY (CERTIFIED BY STAMP)",
            ["dossier_removed_record"] = "抹消  REMOVED FROM RECORD",
            ["dossier_passage_n"] = "PASSAGE {0}",
            ["dossier_redact"] = "Redact",
            ["dossier_limit"] = "Limit",
            ["toast_demotion_limit"] = "Demotion limit: max {0} redaction(s) per dossier.",
            ["toast_passage_redacted"] = "Passage permanently redacted (-1 Archive Integrity).",
            ["dossier_restored_fallback"] = "復元 · RESTORED BY AUDIT",
            ["dossier_conflict_footer"] = "証拠矛盾 · Evidence conflicts with {0} ({1} passage(s)). Redact highlighted lines to unlock stamp.",
            ["dossier_sign_file"] = "Sign & File ->",
            ["toast_signed_filed"] = "Signed and filed (署名発効).",
            ["dossier_footer_idle"] = "Hover stamps on the right to check for testimony conflicts, or click [Redact] to cut lines.",
            ["dossier_footer_ready"] = "Ready: {0} ({1}). Click the paper to stamp.",
            ["dossier_block_msg"] = "証拠矛盾 · Evidence does not match {0}. Redact the conflicting passage(s) first.",

            ["booklet_header"] = "INTERACTIVE BOOKLET · {0}",
            ["booklet_default_scene"] = "Edo, 1776",
            ["booklet_replay"] = "Replay Tale",
            ["booklet_inspect"] = "Inspect ↗",
            ["booklet_later_echo"] = "LATER ECHO",
            ["booklet_hist_note_prefix"] = "[Historian's Note] ",
            ["booklet_hide_note"] = "Hide Note",
            ["booklet_source_note"] = "Source Note",
            ["booklet_stamped"] = "STAMPED: {0}",
            ["booklet_epilogue_prompt"] = "Epilogue reached! Now pick up a wooden stamp on the right and press it anywhere on this booklet before turning it in.",

            // Rules Sheet
            ["rules_tab_open"] = "R\nU\nL\nE\nS\n>",
            ["rules_tab_closed"] = "<\nR\nU\nL\nE\nS",
            ["rules_directives"] = "{0} DIRECTIVES ({1})",

            // Evening Returns
            ["returns_header"] = "EVENING RETURNS · {0} ({1}/{2})",
            ["returns_sec_action"] = "RECOMMENDED ACTION",
            ["returns_sec_conseq"] = "SIMULATED CONSEQUENCE",
            ["returns_sec_omitted"] = "WHAT THE RECORD LEFT OUT",
            ["returns_sec_note"] = "HISTORIAN'S NOTE",
            ["returns_hide_note"] = "Hide Historian's Note",
            ["returns_show_note"] = "Historian's Note",
            ["returns_proceed"] = "Proceed ->",
            ["returns_next"] = "Next Return ->",

            // Bombshell
            ["bombshell_header"] = "URGENT BOMBSHELL DISPATCH · SECTION CHIEF NAKAMURA",
            ["bombshell_intro"] = "One or more of your filings crossed a political red line for this legal regime:",
            ["bombshell_rework"] = "Re-work the Shift",
            ["bombshell_stand"] = "Stand by Record",

            // Hearing Mode B
            ["hearing_hist_note"] = "Historian's Note",
            ["hearing_sign_card"] = "署名 SIGN CARD",
            ["hearing_sign_warn"] = "Signing commits the record immediately.\n(署名発効)",
            ["hearing_signed_stamp"] = "SIGNED\n(署名発効)",
            ["hearing_brush_prompt"] = "(brush-sign\nhere)",
            ["hearing_sealed_note"] = "Record sealed.\nRedactions locked.",
            ["hearing_continue"] = "Continue ->",
            ["hearing_sign_commit"] = "Sign & Commit",
            ["hearing_sign_hint"] = "Finish any brush redactions before signing. Signing is final.",
            ["hearing_default_title"] = "PETITION",
            ["hearing_instruction"] = "Admit each witness line into the record (Sympathy) or redact it permanently with the Sumi Brush (Obedience).",
            ["hearing_passage_removed"] = "PASSAGE {0} · 抹消 REMOVED FROM RECORD (OBEDIENCE +1)",
            ["hearing_passage_restored"] = "PASSAGE {0} · 復元 RESTORED",
            ["hearing_passage_admitted"] = "PASSAGE {0} · 承認 ADMITTED",
            ["hearing_passage_pending"] = "PASSAGE {0} · PENDING",
            ["hearing_admitted_btn"] = "Admitted",
            ["hearing_admit_btn"] = "Admit",
            ["hearing_redact_btn"] = "Redact",
            ["hearing_admit_react"] = "Thank you, clerk. At least those words will stay in the record.",
            ["hearing_brush_on"] = "筆 BRUSH",
            ["hearing_brush_off"] = "筆 PAUSED",
            ["hearing_undo"] = "戻 UNDO",
            ["hearing_closing_redacted_fallback"] = "The signed record is closed. What you crossed out does not enter the register.",
            ["hearing_closing_unredacted_fallback"] = "The signed record is closed with your words intact.",

            // Era Complete
            ["done_header"] = "{0} COMPLETE  ·  {1}",
            ["done_summary"] = "Filed {0} dossier(s) and signed {1} witness hearing(s) under {2} ({3}).",
            ["done_standing_after"] = "BUREAU STANDING AFTER {0}",
            ["axis_obedience"] = "MINISTRY OBEDIENCE",
            ["axis_obedience_sub"] = "State edicts enforced & sensitive testimony redacted",
            ["axis_sympathy"] = "LOCAL SYMPATHY",
            ["axis_sympathy_sub"] = "Communities heard & witness petitions protected",
            ["axis_archive"] = "FOLKLORE ARCHIVE",
            ["axis_archive_sub"] = "Names, variants & local context preserved intact",
            ["axis_delta_pos"] = "+{0} this era",
            ["axis_delta_neg"] = "{0} this era",
            ["axis_delta_zero"] = "0 this era",
            ["axis_total_fmt"] = "Total: {0}   ({1})",
            ["done_trajectory"] = "CURRENT TRAJECTORY: {0}",
            ["done_next_hint"] = "Earlier stamps may resurface as follow-up papers when Meiji law shifts next era.",
            ["done_final_hint"] = "Final shift filed. Open the 1912 Archive Ledger to compare every local account.",
            ["btn_title_screen"] = "Title Screen",
            ["done_proceed_to"] = "Proceed to {0} ->",
            ["done_view_ending"] = "View 1912 Ending ->",

            // Punishment Layer
            ["review_demotion_fallback"] = "PERFORMANCE REVIEW · DEMOTION (降格)",
            ["review_reprimand_fallback"] = "PERFORMANCE REVIEW · FIRST WARNING (人事考課)",
            ["review_strike_badge"] = "STRIKE {0} OF 3  ·  ERA OBEDIENCE: {1}% (REQUIRED: {2}%)",
            ["review_memo_header"] = "PERSONNEL BUREAU MEMORANDUM · TOKYO PREFECTURE",
            ["review_demotion_body_fallback"] = "Repeated mismatch on \"{dossierTitle}\".",
            ["review_reprimand_body_fallback"] = "Mismatch flagged on \"{dossierTitle}\".",
            ["review_demotion_flavor_fallback"] = "Redaction allowance reduced by one stroke per dossier.",
            ["review_reprimand_flavor_fallback"] = "One more failure, and you will be reassigned. (転属警告)",
            ["review_ack_btn"] = "Acknowledge & View Standing ->",
            ["review_recent_fallback"] = "your recent filings",

            ["petition_title_fallback"] = "PETITION AT THE OFFICE DOOR (門前請願)",
            ["petition_crowd_banner"] = "POPULACE GRIEVANCE REACHED ({0}/{1}) · VILLAGERS HOLDING REMOVED TABLETS & REDACTED COPIES",
            ["petition_body_fallback"] = "A crowd has gathered at the office gate demanding you pull back your recent filings.",
            ["petition_cap_label_fallback"] = "Capitulate: undo recent filings",
            ["petition_cap_effect_fallback"] = "Withdraw up to 3 recent filings and take an obedience penalty.",
            ["petition_hold_label_fallback"] = "Hold firm: bolt the gate",
            ["petition_hold_effect_fallback"] = "Sympathy bottoms out, your ending locks to Obedient Index, and hearings stop.",
            ["petition_capitulate_btn"] = "Capitulate",
            ["petition_hold_btn"] = "Hold Firm",
            ["toast_capitulate"] = "Recent filings returned to your stack (-{0} Obedience).",
            ["toast_hold_firm"] = "Gate bolted. Witnesses will no longer attend hearings.",

            ["audit_title_fallback"] = "INSPECTOR REDACTION AUDIT (抹消監査)",
            ["audit_body_fallback"] = "An inspector reviewed your heavy redactions and restored three passages in red ink.",
            ["audit_restored_hdr"] = "RESTORED PASSAGES (復元)  ·  OBEDIENCE PENALTY: -{0}",
            ["audit_item_fmt"] = "• Passage [{0}]: ink block removed, marked 復元 in vermilion ink.\n",
            ["audit_item_fallback"] = "• Three recent passages restored with vermilion marginal notes (復元).",
            ["audit_return_btn"] = "Return to Desk ->",

            // Endings & Archive Ledger
            ["ending_dismissal_title"] = "Dismissal",
            ["ending_dismissal_subtitle"] = "DISMISSAL (免職)",
            ["ending_dismissal_summary"] = "Three performance review failures ended your appointment. A replacement clerk took your seat the same afternoon.",
            ["ending_dismissal_epilogue"] = "Three consecutive performance failures sealed your personnel file. Through the lattice you watched the successor clerk sit down at the same wooden desk facing the same dossiers.\n\nHe used fewer words.",
            ["ending_obedient_title"] = "The Obedient Index",
            ["ending_obedient_summary"] = "The ministry commends a tidy index. A family searching it for the name of a priest finds only the heading under which the office investigated him.",
            ["ending_obedient_locked_summary"] = "The ministry commends a tidy index. After you bolted the office gate, no witness ever came back to contest the headings.",
            ["ending_sympathetic_title"] = "The Sympathetic Register",
            ["ending_sympathetic_summary"] = "People remember which clerk heard them out. When your transfer comes, the next occupant inherits a drawer full of names and unfinished petitions.",
            ["ending_folklore_title"] = "The Accidental Folklore Archive",
            ["ending_folklore_summary"] = "One bureau index has grown into a collection of tellers, places and variants. A later reader can put two accounts of the same night beside one another.",

            ["epilogue_obedient"] =
                "June 1912. Your last inkstone dries on a spotless prefectural register. Every temple closure, medium ban, and medical referral sits neatly under the heading Tokyo wanted.\n\n" +
                "The Home Ministry praises your discipline and holds up your desk as a model of modern order. Outside the capital, families looking through your volumes for a grandmother's tablet, a petitioner's vow, or a village healer's name find only dry notices of prohibition.\n\n" +
                "Your index shows how far classification could reach, simply by deciding whose voice never made it onto the page.",
            ["epilogue_sympathetic"] =
                "June 1912. A transfer order arrives with the morning post. Senior reviewers complain that your files read less like state directives and more like petitions from the countryside.\n\n" +
                "Before you clear your blotter, letters keep coming from Sagami, Hiratsuka, and Shimane, sent by pilgrims, relatives, and tellers who remember a clerk who left their names alone. Your replacement inherits a drawer full of appeals and unfinished inquiries.\n\n" +
                "The ministry can move the clerk, while the people you refused to erase stay written on its shelves.",
            ["epilogue_folklore"] =
                "June 1912. Four decades of changing Meiji edicts sit bound together on your desk. When one regime called for suppression and the next called for registration, you kept the teller's name, the place, and the variant next to the official stamp.\n\n" +
                "By accident, your prefectural files turned into a working archive of local custom, echoing the wider turn from Meiji monster-policing to modern folklore study. Later readers can set an official edict right beside a woodblock print and a village story.\n\n" +
                "Every box still leaves something outside its border, and your pages remind anyone who opens them to look for what was left out.",

            ["ending_early_term"] = "EARLY TERMINATION · {0}",
            ["ending_1912_hdr"] = "1912 EPILOGUE  ·  {0}",
            ["ending_status_dismissed"] = "DISMISSED · STRIKE 3/3",
            ["ending_status_full"] = "FULL CAREER (1869–1912)",
            ["ending_status_partial"] = "PARTIAL CAREER",
            ["axis_short_obedience"] = "OBEDIENCE: {0}",
            ["axis_short_sympathy"] = "SYMPATHY: {0}",
            ["axis_short_archive"] = "ARCHIVE: {0}",
            ["ending_footer_note"] = "Fictional Meiji epilogue grounded in HIST 169 sources.",
            ["ending_label"] = "ENDING: {0}",
            ["btn_ledger"] = "1912 Archive Ledger ->",
            ["btn_credits"] = "Acknowledgements & Credits ->",

            ["ledger_header"] = "THE 1912 ARCHIVE LEDGER  ·  {0}",
            ["ledger_badge_dismissed"] = "EARLY DISMISSAL (免職)",
            ["ledger_badge_full"] = "FULL CAREER (1869–1912)",
            ["ledger_badge_partial"] = "PARTIAL CAREER RECORD",
            ["ledger_badge_line"] = "{0}  ·  Ending: {1}",
            ["ledger_col_left"] = "WHAT HAPPENED LOCALLY (EVIDENCE & WITNESS)",
            ["ledger_col_right"] = "WHAT YOUR BUREAU RECORD PRESERVED OR ERASED",
            ["ledger_stamped"] = "STAMPED: {0}",
            ["ledger_erased"] = "  ({0} passage(s) erased)",
            ["ledger_unredacted"] = "  (unredacted)",
            ["ledger_action_line"] = "\nAction: {0}",
            ["ledger_omitted_line"] = "\nOmitted: {0}",
            ["ledger_hearing_left"] = "[HEARING · {0}]\n{1}",
            ["ledger_hearing_right"] = "SIGNED RECORD (署名発効)\nRedacted {0} of {1} passage(s); preserved {2} in the register.",
            ["btn_back_epilogue"] = "<- 1912 Epilogue",
            ["btn_new_career"] = "New Career (1870)",

            // Acknowledgements & Credits
            ["credits_header"] = "GHOST GOD GO  ·  ACKNOWLEDGEMENTS & CREDITS",
            ["credits_designer"] = "DESIGNED & CREATED BY MICHAEL YAO",
            ["credits_inst_body"] =
                "HIST 169 Final Project\n\n" +
                "Special Acknowledgements:\n" +
                "Pomona College  &  Harvey Mudd College\n\n" +
                "Thank you to our professors, classmates, and the Claremont Colleges community for supporting this historical game design project.",
            ["credits_refs_hdr"] = "DESIGN REFERENCES, ARCHIVES & TOOLS",
            ["credits_refs_body"] =
                "• Desk gameplay & inspection reference: UT Austin JapanLab (The Censor's Desk & Ready, Set, Yokohama!)\n" +
                "• Fictional bureau framing inspiration: Shō Aimoto (Kemono Jihen)\n" +
                "• Historical scholarship: Josephson, Ketelaar, Williams, Foster, Walthall, Yanagita, McMullin, Burns\n" +
                "• Public-domain prints: The Metropolitan Museum of Art, Library of Congress, National Diet Library of Japan, Rijksmuseum, NIJL, and Okayama Prefectural Library\n" +
                "• Fonts: Jersey 20 (SIL OFL), Fusion Pixel 12px (SIL OFL), Tinos (SIL OFL)\n" +
                "• Thanks for playing Ghost God Go: The Bureau Desk.",
            ["btn_back_ledger"] = "<- 1912 Archive Ledger",

            // Lightbox Modal
            ["lightbox_header"] = "HISTORICAL EVIDENCE & HISTORIAN'S NOTE",
            ["lightbox_close"] = "Close",
            ["lightbox_print_record"] = "PRINT RECORD",
            ["lightbox_artist"] = "Artist: {0}",
            ["lightbox_institution"] = "Institution: {0}",
            ["lightbox_accession"] = "Accession: {0}",
            ["lightbox_license"] = "License: {0}",
            ["lightbox_hist_note"] = "HISTORIAN'S NOTE",
            ["lightbox_citation"] = "CITATION"
        };

        private static readonly Dictionary<string, string> _zh = new Dictionary<string, string>
        {
            // Errors
            ["err_title"] = "局务档案数据错误",
            ["err_missing"] = "未找到 Resources/Data/BureauData.json。请运行数据同步工具填充局务卷宗。",
            ["err_parse"] = "解析 BureauData.json 失败：{0}",

            // Cold-Open Intro Brief
            ["intro_header"] = "任职辞令 · 局务公函",
            ["intro_subtitle"] = "神鬼行 · 明治 1869–1912",
            ["intro_script"] =
                "东京府 · 怪异事务局（虚构衙门）\n" +
                "日期：明治时代，1869–1912\n\n" +
                "任命：你是新近派驻本局案头的见习书记官。\n\n" +
                "神明、幽灵、神社请愿、狐凭奇案与浮世绘妖怪图鉴将陆续送至你的案前。随着明治法令在脚下不断翻覆，你必须为每份卷宗盖上印章：迷信、宗教、国家祭祀，或民俗。\n\n" +
                "若将威烈神明贬作荒诞鬼魅，或将作祟精怪捧为国家祭祀——看看最后回到你案头的会是什么。",
            ["intro_hint_done"] = "按回车键或点击右侧按钮打开局务日志。",
            ["intro_hint_typing"] = "公函录入中……点击跳过或按回车键。",
            ["intro_btn_enter"] = "进入局务日志 ->",
            ["intro_btn_skip"] = "跳过打字 ->",

            // Main Menu
            ["menu_kicker"] = "局务日志",
            ["menu_title"] = "神鬼行",
            ["menu_subtitle"] = "怪异事务局案头 · 1869–1912",
            ["menu_continue"] = "继续任职",
            ["menu_story"] = "开始故事",
            ["menu_chapters"] = "章节选择",
            ["menu_colophon"] = "版权与文献",
            ["menu_sound_on"] = "音效：开",
            ["menu_sound_off"] = "音效：关",
            ["menu_quit"] = "退出",
            ["menu_quit_toast"] = "请关闭窗口以退出程序。",
            ["menu_footer"] = "HIST 169 · 虚构明治衙门框架",
            ["lang_label"] = "语言 / Language / 言語",

            // Chapter Select
            ["chap_header"] = "章节选择 · 明治法制流变",
            ["chap_filed"] = "已归档",
            ["chap_replay"] = "重温",
            ["chap_begin"] = "开始",
            ["btn_back"] = "<- 返回",

            // Colophon
            ["colophon_header"] = "版权说明、文献来源与制作致谢",
            ["colophon_sec_designer"] = "作者与鸣谢",
            ["colophon_body_designer"] =
                "设计与制作：Michael Yao（HIST 169 期末项目）。\n" +
                "谨向波莫纳学院（Pomona College）与哈维·穆德学院（Harvey Mudd College）致以诚挚谢意，感谢两校对本课程及历史游戏项目的支持。",
            ["colophon_sec_argument"] = "历史论点与框架说明",
            ["colophon_body_argument"] =
                "《神鬼行：怪异事务局》（HIST 169 期末项目）探讨明治官僚如何在不断更迭的法律体制下（1869–1912），将地方上报的种种习俗与异象划归为「迷信」「宗教」「国家祭祀」或「民俗」。怪异事务局、中村课长与听证室均属虚构框架，灵感源自蓝本松《怪物事变》与得州大学奥斯汀分校 JapanLab 的《The Censor's Desk》；每桩案件、年份与法令均有实证文献支撑。",
            ["colophon_sec_sources"] = "核心研究与原始史料",
            ["colophon_body_sources"] =
                "• Jason Ānanda Josephson，《The Invention of Religion in Japan》（2012）第6章；JJRS 33.1（2006）。\n" +
                "• James Edward Ketelaar，《Of Heretics and Martyrs in Meiji Japan》（1990）第2章。\n" +
                "• Duncan Ryūken Williams，《The Other Side of Zen》（2005）第4章（道了大权现）。\n" +
                "• Michael Dylan Foster，《Pandemonium and Parade》（2009）第2–3章（鸟山石燕与井上圆了）。\n" +
                "• Anne Walthall，〈The Sakura Sogoro Story〉，《Peasant Uprisings in Japan》（1991）。\n" +
                "• 柳田国男《远野物语》（1910）；鸟山石燕《画图百鬼夜行》（1776/1805）。\n" +
                "• 内务省乙第三十一号达（1879）；内务省令第十六号（1908年9月29日）。",
            ["colophon_sec_prints"] = "馆藏公有领域浮世绘与文献图像（{0}幅）",

            // Sound & Settings
            ["sound_header"] = "音效、语言与辅助设置",
            ["sound_volume"] = "主音量：{0}%",
            ["sound_muted"] = "音频：已静音（点击取消静音）",
            ["sound_enabled"] = "音频：已开启（点击静音）",
            ["sound_motion_on"] = "减弱动态：开（即时切换）",
            ["sound_motion_off"] = "减弱动态：关（像素动画）",

            // Briefing
            ["btn_menu"] = "主菜单",
            ["btn_manual"] = "手册",
            ["btn_close_esc"] = "关闭 (Esc)",
            ["manual_header"] = "官署分类手册 · 印章与时期训示",
            ["manual_era_fallback"] = "当前时期训示",
            ["chapter_intro_directives"] = "官署训示 · 办案前必读",
            ["chapter_intro_memo"] = "案桌备忘",
            ["chapter_intro_hint"] = "点击任意处或按任意键开始班次",
            ["chapter_intro_btn"] = "进入班次 ->",
            ["btn_inspect_note"] = "鉴赏与史注",
            ["briefing_default_masthead"] = "局务公报",
            ["briefing_source"] = "来源：{0}",
            ["briefing_caption_done"] = "{0}（{1}）— {2}\n点击下方打卡上岗，开始本日局务案头工作。",
            ["briefing_caption_typing"] = "{0}（{1}）— {2}\n点击公报任意位置即可立即显示全文。",
            ["briefing_btn_clockin"] = "打卡上岗 ->",
            ["briefing_btn_skip"] = "跳过打字",

            // Desk Mode A
            ["tray_sign_file"] = "署名归档！",
            ["tray_default"] = "提出 归档盘",
            ["toast_filed_in_tray"] = "卷宗已投入「{0}」归档盘。",
            ["toast_booklet_locked"] = "请先阅读《百物语之终焰》至尾声，再行盖章。",
            ["toast_stamp_first"] = "请先为卷宗加盖分类印章，再放入归档盘。",
            ["desk_files"] = "待办 ({0})",
            ["toast_file_open_first"] = "请先办结当前卷宗，再抽取下一份。",
            ["desk_clock_out"] = "退勤 下班",
            ["desk_clock_in"] = "出勤 当值",
            ["toast_finish_remaining"] = "尚余 {0} 份卷宗未办结，暂不可退勤。",
            ["desk_integrity"] = "完整度",
            ["desk_integrity_minus"] = "完整度 -1",
            ["desk_grievance"] = "民怨 {0}/{1}",
            ["desk_demoted"] = "降职 · 每卷限涂{0}处",
            ["desk_conflict_badge"] = "证据矛盾",
            ["desk_conflict_short"] = "矛盾",
            ["desk_empty_stack"] = "点击左侧【待办卷宗】\n抽取下一桩案件置于案头。",
            ["desk_empty_done"] = "本班全部卷宗均已归档。\n请点击左下角【退勤考勤卡】结束当值。",

            // Tutorial 6 steps
            ["tut_header"] = "入职导览 · 第 {0}/6 步",
            ["tut_step1"] = "布告栏上的红字是唯一作数的真理。点击左侧【待办】调出首份卷宗。",
            ["tut_step_conflict"] = "高亮证词与「{0}」相冲突。请点击【涂黑】（消耗档案完整度）或改选无冲突的印章。",
            ["tut_step2"] = "每份卷宗需经两步：先盖章，再署名。悬停右侧木印可查证词冲突，亦可展开下方【规则】查阅。",
            ["tut_step3"] = "先盖章，后署名。拾取右侧木印——若执意加盖冲突类别，须先涂黑对应证词。",
            ["tut_step4"] = "已无证词冲突！点击卷宗纸面即可加盖「{0}」印章。",
            ["tut_step5"] = "现点击【署名归档】（或上方归档盘）提交。署名即刻生效，归档后不可更改。",
            ["tut_step6"] = "当值完成！点击左下角【退勤卡】查收晚间回执。",

            // Standard Dossier & Booklet
            ["dossier_followup"] = "分类失效 · 后续追报",
            ["dossier_casefile"] = "卷宗 · {0}",
            ["dossier_main_file"] = "主卷宗",
            ["dossier_field_note"] = "实地手记",
            ["dossier_brush_on"] = "墨刷：开",
            ["dossier_sumi_brush"] = "墨刷涂黑",
            ["dossier_report_summary"] = "案情摘要",
            ["dossier_recorded_testimony"] = "在案证词（随印生效）",
            ["dossier_removed_record"] = "抹消  已从档案删除",
            ["dossier_passage_n"] = "证词 {0}",
            ["dossier_redact"] = "涂黑",
            ["dossier_limit"] = "已达上限",
            ["toast_demotion_limit"] = "降职限制：每份卷宗最多涂黑 {0} 处。",
            ["toast_passage_redacted"] = "该段证词已永久涂黑（档案完整度 -1）。",
            ["dossier_restored_fallback"] = "复原 · 监察恢复",
            ["dossier_conflict_footer"] = "证据矛盾 · 证词与「{0}」冲突（{1} 处）。须先涂黑高亮段落方可盖印。",
            ["dossier_sign_file"] = "署名归档 ->",
            ["toast_signed_filed"] = "已署名归档（署名即生效）。",
            ["dossier_footer_idle"] = "悬停右侧印章可查看证词冲突，或点击【涂黑】抹去不利语句。",
            ["dossier_footer_ready"] = "就绪：{0}（{1}）— 点击纸面加盖印章！",
            ["dossier_block_msg"] = "证据矛盾 · 纸面证据与「{0}」不符，请先涂黑冲突段落。",

            ["booklet_header"] = "互动册子 · {0}",
            ["booklet_default_scene"] = "江户，1776年",
            ["booklet_replay"] = "重读此册",
            ["booklet_inspect"] = "鉴赏 ↗",
            ["booklet_later_echo"] = "— 后世回响 —",
            ["booklet_hist_note_prefix"] = "【史家按语】",
            ["booklet_hide_note"] = "收起史注",
            ["booklet_source_note"] = "文献按语",
            ["booklet_stamped"] = "已盖印：{0}",
            ["booklet_epilogue_prompt"] = "已读至尾声！请拾取右侧木印，在册面任意位置加盖印章后提交归档。",

            // Rules Sheet
            ["rules_tab_open"] = "规\n则\n>",
            ["rules_tab_closed"] = "<\n规\n则",
            ["rules_directives"] = "{0} 训令要点（{1}）",

            // Evening Returns
            ["returns_header"] = "晚间回执 · {0}（{1}/{2}）",
            ["returns_sec_action"] = "批示措施",
            ["returns_sec_conseq"] = "推演后果",
            ["returns_sec_omitted"] = "档案遗漏之处",
            ["returns_sec_note"] = "史家按语",
            ["returns_hide_note"] = "收起史家按语",
            ["returns_show_note"] = "史家按语",
            ["returns_proceed"] = "继续 ->",
            ["returns_next"] = "下一份回执 ->",

            // Bombshell
            ["bombshell_header"] = "紧急急电 · 中村课长",
            ["bombshell_intro"] = "你今日提交的部分卷宗触碰了本时期法令的政治红线：",
            ["bombshell_rework"] = "重办本班卷宗",
            ["bombshell_stand"] = "坚持原判归档",

            // Hearing Mode B
            ["hearing_hist_note"] = "史家按语",
            ["hearing_sign_card"] = "署名 签字卡",
            ["hearing_sign_warn"] = "署名即生效。\n签字即刻归档。",
            ["hearing_signed_stamp"] = "已署名\n（署名生效）",
            ["hearing_brush_prompt"] = "（在此落笔\n署名）",
            ["hearing_sealed_note"] = "笔录已封存。\n涂黑内容已锁定。",
            ["hearing_continue"] = "继续 ->",
            ["hearing_sign_commit"] = "署名并归档",
            ["hearing_sign_hint"] = "请先完成墨刷涂黑再署名。署名后不可撤销。",
            ["hearing_default_title"] = "请愿笔录",
            ["hearing_instruction"] = "点击【采纳】将证词载入档案（提升民心），或以墨刷永久【涂黑】（提升服从）。",
            ["hearing_passage_removed"] = "证词 {0} · 抹消 已从档案删除（服从 +1）",
            ["hearing_passage_restored"] = "证词 {0} · 复原 已恢复",
            ["hearing_passage_admitted"] = "证词 {0} · 采纳 已入档",
            ["hearing_passage_pending"] = "证词 {0} · 待裁定",
            ["hearing_admitted_btn"] = "已采纳",
            ["hearing_admit_btn"] = "采纳",
            ["hearing_redact_btn"] = "涂黑",
            ["hearing_admit_react"] = "多谢书记官。至少这几句话还能留在公文里。",
            ["hearing_brush_on"] = "笔 墨刷",
            ["hearing_brush_off"] = "笔 暂停",
            ["hearing_undo"] = "撤 撤销",
            ["hearing_closing_redacted_fallback"] = "笔录业已签封。凡被你涂去的字句，皆不入公簿。",
            ["hearing_closing_unredacted_fallback"] = "笔录业已签封，证人原话完整留存。",

            // Era Complete
            ["done_header"] = "{0} 办结  ·  {1}",
            ["done_summary"] = "本时期（{2}，{3}）共归档卷宗 {0} 份，签署听证笔录 {1} 份。",
            ["done_standing_after"] = "{0} 结束后局务评定",
            ["axis_obedience"] = "省厅服从度",
            ["axis_obedience_sub"] = "贯彻中央法令并删削敏感证词",
            ["axis_sympathy"] = "地方民心",
            ["axis_sympathy_sub"] = "倾听地方陈情并保全证人诉求",
            ["axis_archive"] = "民俗档案",
            ["axis_archive_sub"] = "完整留存讲述者姓名、异文与地方语境",
            ["axis_delta_pos"] = "本时期 +{0}",
            ["axis_delta_neg"] = "本时期 {0}",
            ["axis_delta_zero"] = "本时期 0",
            ["axis_total_fmt"] = "累计：{0}  （{1}）",
            ["done_trajectory"] = "当前结局走向：{0}",
            ["done_next_hint"] = "明治法令进入下阶段后，前期盖印的案件可能以追报形式重返案头。",
            ["done_final_hint"] = "末班已结。请查阅《1912年档案总账》，对照地方实情与官府记录。",
            ["btn_title_screen"] = "返回标题",
            ["done_proceed_to"] = "进入 {0} ->",
            ["done_view_ending"] = "查看 1912 结局 ->",

            // Punishment Layer
            ["review_demotion_fallback"] = "人事考课 · 降格处分（降格）",
            ["review_reprimand_fallback"] = "人事考课 · 首次诫告（人事考課）",
            ["review_strike_badge"] = "第 {0}/3 次记过  ·  本时期服从率：{1}%（要求：{2}%）",
            ["review_memo_header"] = "东京府人事课 · 内部训诫备忘录",
            ["review_demotion_body_fallback"] = "卷宗《{dossierTitle}》再次出现分类失当。",
            ["review_reprimand_body_fallback"] = "卷宗《{dossierTitle}》存在分类失当。",
            ["review_demotion_flavor_fallback"] = "每份卷宗允许的涂黑次数减少一笔。",
            ["review_reprimand_flavor_fallback"] = "若再有一次考课不达标，将予调职处分。（转属警告）",
            ["review_ack_btn"] = "签收并查看评定 ->",
            ["review_recent_fallback"] = "近期提交的卷宗",

            ["petition_title_fallback"] = "门前请愿（門前請願）",
            ["petition_crowd_banner"] = "民怨已达临界（{0}/{1}） · 乡民手举被撤牌位与涂黑文书聚于衙门外",
            ["petition_body_fallback"] = "大批民众聚集在事务局木门前，要求你撤回近期多项处置。",
            ["petition_cap_label_fallback"] = "妥协让步 — 撤回近期卷宗",
            ["petition_cap_effect_fallback"] = "撤回最多 3 份近期卷宗重办，并扣除省厅服从度。",
            ["petition_hold_label_fallback"] = "强硬闭门 — 闩紧衙门",
            ["petition_hold_effect_fallback"] = "地方民心归零，结局锁定为「顺从索引」，后续听证全面取消。",
            ["petition_capitulate_btn"] = "妥协让步",
            ["petition_hold_btn"] = "强硬闭门",
            ["toast_capitulate"] = "近期卷宗已退回案头待办叠（服从度 -{0}）。",
            ["toast_hold_firm"] = "衙门已闩闭，此后不再有证人前来听证。",

            ["audit_title_fallback"] = "监察涂黑审计（抹消監査）",
            ["audit_body_fallback"] = "监察官审查了你过度涂黑的卷宗，并以朱笔恢复了三段证词。",
            ["audit_restored_hdr"] = "朱笔恢复段落（复原）  ·  服从度惩罚：-{0}",
            ["audit_item_fmt"] = "• 证词 [{0}] — 墨块已清除，旁注朱红「復元」印记。\n",
            ["audit_item_fallback"] = "• 最近三段涂黑证词已以朱红眉批恢复（復元）。",
            ["audit_return_btn"] = "返回案头 ->",

            // Endings & Archive Ledger
            ["ending_dismissal_title"] = "革职免官",
            ["ending_dismissal_subtitle"] = "免职处分（免職）",
            ["ending_dismissal_summary"] = "连续三次考课不达标终结了你的任期。当天下午便有新任书记官坐进了你的席位。",
            ["ending_dismissal_epilogue"] = "连续三次考课失利封存了你的人事档案。透过木格窗，你看见接任的书记官坐回同一张木桌前，面对同样的卷宗。\n\n他写下的字，比你少得多。",
            ["ending_obedient_title"] = "顺从的索引",
            ["ending_obedient_summary"] = "内务省嘉奖你整洁划一的目录。然而寻访僧侣姓名的家属翻遍卷宗，只能看见官署对其立案调查的分类名目。",
            ["ending_obedient_locked_summary"] = "内务省嘉奖你整洁划一的目录。自从你闩紧衙门大门，再也没有证人回来质疑任何分类名目。",
            ["ending_sympathetic_title"] = "体恤的簿册",
            ["ending_sympathetic_summary"] = "乡民记得哪位书记官曾耐心听他们陈情。当你奉命调任，继任者接手的是一抽屉姓名与尚未结案的请愿书。",
            ["ending_folklore_title"] = "意外诞生的民俗档案",
            ["ending_folklore_summary"] = "一部官署索引悄然长成了讲述者、地名与异文的汇编。后世读者得以将同一夜的两种叙述并置对照。",

            ["epilogue_obedient"] =
                "1912年6月。你最后一池研墨在一册纤尘不染的府厅簿录上干涸。每一桩废寺令、禁巫令与转诊通知，都整整齐齐地归入东京要求的类目之下。\n\n" +
                "内务省嘉奖你的纪律，将你的案头树为近代秩序的典范。然而走出京城，在你的卷宗里寻找祖母牌位、请愿誓词或乡间行医者姓名的家属，所能见到的唯有冷冰冰的取缔告示。\n\n" +
                "你的索引证明：分类本身就能治理一个国家——只需决定谁的声音永远无法登上纸面。",
            ["epilogue_sympathetic"] =
                "1912年6月。一纸调令随晨邮而至。上级审阅官抱怨，你的卷宗读起来不像中央训令，倒更像乡野寄来的陈情书。\n\n" +
                "收拾案头之前，来自相模、平冢与岛根的书信仍在不断寄达——寄信人是香客、亲属与口述者，他们记得曾有一位书记官没有抹去他们的名字。你的继任者将接手一抽屉满溢的申诉与未竟调查。\n\n" +
                "省厅可以调离书记官，但你拒绝抹去的那些人，仍留在书架的字里行间。",
            ["epilogue_folklore"] =
                "1912年6月。跨越四十载更迭的明治法令在你的案头装订成册。此一政令要求取缔、彼一政令要求登记之时，你在官印之旁一并留住了讲述者的姓名、地名与异文。\n\n" +
                "无心插柳之间，你的府厅卷宗化作了一种崭新的存在：一部鲜活习俗的档案馆，呼应着明治时代从「取缔妖怪」走向近代民俗学的历史转向。后世读者得以把官府法令与浮世绘版画、村落传闻并列细读。\n\n" +
                "任何分类框格终究会漏掉框外之物——但你的纸页会提醒每一位翻阅者，去追问究竟是什么被留在了外面。",

            ["ending_early_term"] = "任期提前终止 · {0}",
            ["ending_1912_hdr"] = "1912 尾声  ·  {0}",
            ["ending_status_dismissed"] = "已免职 · 记过 3/3",
            ["ending_status_full"] = "完整任期（1869–1912）",
            ["ending_status_partial"] = "部分任期记录",
            ["axis_short_obedience"] = "服从：{0}",
            ["axis_short_sympathy"] = "民心：{0}",
            ["axis_short_archive"] = "档案：{0}",
            ["ending_footer_note"] = "本虚构明治尾声取材自 HIST 169 实证史料。",
            ["ending_label"] = "结局：{0}",
            ["btn_ledger"] = "1912 档案总账 ->",
            ["btn_credits"] = "鸣谢与制作名单 ->",

            ["ledger_header"] = "1912 年档案总账  ·  {0}",
            ["ledger_badge_dismissed"] = "提前免职（免職）",
            ["ledger_badge_full"] = "完整任期（1869–1912）",
            ["ledger_badge_partial"] = "部分任期记录",
            ["ledger_badge_line"] = "{0}  ·  结局：{1}",
            ["ledger_col_left"] = "地方实情（证据与证人陈述）",
            ["ledger_col_right"] = "你的官署档案留存或抹去了什么",
            ["ledger_stamped"] = "盖印：{0}",
            ["ledger_erased"] = "（抹去 {0} 段证词）",
            ["ledger_unredacted"] = "（未涂黑）",
            ["ledger_action_line"] = "\n处置：{0}",
            ["ledger_omitted_line"] = "\n遗漏：{0}",
            ["ledger_hearing_left"] = "【听证 · {0}】\n{1}",
            ["ledger_hearing_right"] = "已署名笔录（署名生效）\n共 {1} 段证词中涂黑 {0} 段，在簿留存 {2} 段。",
            ["btn_back_epilogue"] = "<- 1912 尾声",
            ["btn_new_career"] = "重开任期（1870）",

            // Acknowledgements & Credits
            ["credits_header"] = "神鬼行  ·  鸣谢与制作名单",
            ["credits_designer"] = "设计与制作：MICHAEL YAO",
            ["credits_inst_body"] =
                "HIST 169 期末项目\n\n" +
                "特别鸣谢：\n" +
                "波莫纳学院（Pomona College） & 哈维·穆德学院（Harvey Mudd College）\n\n" +
                "衷心感谢授课教授、同学们以及克莱蒙特学院联盟（Claremont Colleges）社区对本历史游戏设计项目的支持。",
            ["credits_refs_hdr"] = "设计参考、馆藏档案与使用工具",
            ["credits_refs_body"] =
                "• 案头玩法与鉴赏界面参考：得州大学奥斯汀分校 JapanLab —《The Censor's Desk》与《Ready, Set, Yokohama!》\n" +
                "• 虚构事务局设定灵感：蓝本松 —《怪物事变》（Kemono Jihen）\n" +
                "• 历史研究文献：Josephson、Ketelaar、Williams、Foster、Walthall、柳田国男、McMullin、Burns\n" +
                "• 公有领域藏品来源：大都会艺术博物馆、美国国会图书馆、日本国立国会图书馆、荷兰国立博物馆、国文学研究资料馆、冈山县立图书馆\n" +
                "• 字体：Jersey 20（SIL OFL）、Fusion Pixel 12px（SIL OFL）、Tinos（SIL OFL）\n" +
                "• 感谢游玩《神鬼行：怪异事务局》。",
            ["btn_back_ledger"] = "<- 1912 档案总账",

            // Lightbox Modal
            ["lightbox_header"] = "历史物证与史家按语",
            ["lightbox_close"] = "关闭",
            ["lightbox_print_record"] = "藏品著录",
            ["lightbox_artist"] = "作者：{0}",
            ["lightbox_institution"] = "馆藏机构：{0}",
            ["lightbox_accession"] = "藏品编号：{0}",
            ["lightbox_license"] = "许可协议：{0}",
            ["lightbox_hist_note"] = "史家按语",
            ["lightbox_citation"] = "文献出处"
        };

        private static readonly Dictionary<string, string> _ja = new Dictionary<string, string>
        {
            // Errors
            ["err_title"] = "事務局アーカイブデータエラー",
            ["err_missing"] = "Resources/Data/BureauData.json が見つかりません。データ同期ツールを実行してください。",
            ["err_parse"] = "BureauData.json の読み込みに失敗しました：{0}",

            // Cold-Open Intro Brief
            ["intro_header"] = "辞令・事務局公文書",
            ["intro_subtitle"] = "神鬼行 · 明治 1869–1912",
            ["intro_script"] =
                "東京府・怪異事務局（架空庁舎）\n" +
                "日付：明治期、1869–1912\n\n" +
                "辞令：貴殿を事務局机務の下級書記に任ずる。\n\n" +
                "神仏、幽霊、神社請願、狐憑き、そして草双紙の妖怪図鑑が次々と机上へ届く。足元で移り変わる明治の法令のもと、一件ごとに「迷信」「宗教」「国祭」「民俗」の印を押さねばならない。\n\n" +
                "荒ぶる神をただの怪異と断じるか、あるいは化け物を国祭へと祀り上げるか——その帰結が、再び貴殿の机へ返ってくる。",
            ["intro_hint_done"] = "Enterキーまたはクリックで事務局日誌を開きます。",
            ["intro_hint_typing"] = "公文書を入力中……スキップまたはEnterキーで全文表示。",
            ["intro_btn_enter"] = "事務局日誌へ ->",
            ["intro_btn_skip"] = "入力をスキップ ->",

            // Main Menu
            ["menu_kicker"] = "事務局日誌",
            ["menu_title"] = "神鬼行",
            ["menu_subtitle"] = "怪異事務局・1869–1912",
            ["menu_continue"] = "続きから",
            ["menu_story"] = "物語を始める",
            ["menu_chapters"] = "章を選択",
            ["menu_colophon"] = "奥付・出典",
            ["menu_sound_on"] = "音声：入",
            ["menu_sound_off"] = "音声：切",
            ["menu_quit"] = "終了",
            ["menu_quit_toast"] = "ウィンドウを閉じて終了してください。",
            ["menu_footer"] = "HIST 169 · 架空明治庁舎フレーム",
            ["lang_label"] = "言語 / Language / 语言",

            // Chapter Select
            ["chap_header"] = "章を選択 · 明治法制の変遷",
            ["chap_filed"] = "提出済",
            ["chap_replay"] = "再挑戦",
            ["chap_begin"] = "開始",
            ["btn_back"] = "<- 戻る",

            // Colophon
            ["colophon_header"] = "奥付・参考文献・制作クレジット",
            ["colophon_sec_designer"] = "制作・謝辞",
            ["colophon_body_designer"] =
                "企画・制作：Michael Yao（HIST 169 最終プロジェクト）。\n" +
                "本講義および歴史ゲーム制作をご支援くださったポモナ大学（Pomona College）ならびにハーベイ・マッド大学（Harvey Mudd College）に深く感謝申し上げます。",
            ["colophon_sec_argument"] = "歴史的論点と架空設定について",
            ["colophon_body_argument"] =
                "『神鬼行：怪異事務局』（HIST 169 最終プロジェクト）は、移り変わる明治の法制（1869–1912）のもと、役人が民間の諸慣行を「迷信」「宗教」「国祭」「民俗」へとどう仕分けたかを検証する作品です。怪異事務局・中村課長・聴聞室は、藍本松『怪物事変』およびテキサス大学オースティン校 JapanLab『The Censor's Desk』に着想を得た架空の枠組みであり、各事案・年号・法令は先行研究および一次史料に基づきます。",
            ["colophon_sec_sources"] = "主要参考文献・一次史料",
            ["colophon_body_sources"] =
                "• Jason Ānanda Josephson, The Invention of Religion in Japan (2012), ch. 6; JJRS 33.1 (2006).\n" +
                "• James Edward Ketelaar, Of Heretics and Martyrs in Meiji Japan (1990), ch. 2.\n" +
                "• Duncan Ryūken Williams, The Other Side of Zen (2005), ch. 4（道了大権現）.\n" +
                "• Michael Dylan Foster, Pandemonium and Parade (2009), chs. 2–3（鳥山石燕・井上円了）.\n" +
                "• Anne Walthall, \"The Sakura Sogoro Story,\" Peasant Uprisings in Japan (1991).\n" +
                "• 柳田國男『遠野物語』（1910）／鳥山石燕『画図百鬼夜行』（1776/1805）。\n" +
                "• 内務省達乙第31号（1879年）／内務省令第16号（1908年9月29日）。",
            ["colophon_sec_prints"] = "所蔵パブリックドメイン版画・史料図版（{0}点）",

            // Sound & Settings
            ["sound_header"] = "音声・言語・アクセシビリティ",
            ["sound_volume"] = "主音量：{0}%",
            ["sound_muted"] = "音声：ミュート中（クリックで解除）",
            ["sound_enabled"] = "音声：有効（クリックでミュート）",
            ["sound_motion_on"] = "動きの軽減：入（即時切替）",
            ["sound_motion_off"] = "動きの軽減：切（ドットアニメ）",

            // Briefing
            ["btn_menu"] = "メニュー",
            ["btn_manual"] = "手引",
            ["btn_close_esc"] = "閉じる (Esc)",
            ["manual_header"] = "官署分類手引 · 印章と各期訓令",
            ["manual_era_fallback"] = "現行期訓令",
            ["chapter_intro_directives"] = "官署訓令 · 審査前必読",
            ["chapter_intro_memo"] = "机上覚書",
            ["chapter_intro_hint"] = "画面クリックまたは任意のキーで勤務開始",
            ["chapter_intro_btn"] = "勤務開始 ->",
            ["btn_inspect_note"] = "図版と史注",
            ["briefing_default_masthead"] = "事務局公報",
            ["briefing_source"] = "出典：{0}",
            ["briefing_caption_done"] = "{0}（{1}）— {2}\n下のボタンから出勤打刻し、本日の机務を開始してください。",
            ["briefing_caption_typing"] = "{0}（{1}）— {2}\n公報の任意の箇所をクリックすると全文を表示します。",
            ["briefing_btn_clockin"] = "出勤打刻・業務開始 ->",
            ["briefing_btn_skip"] = "全文表示",

            // Desk Mode A
            ["tray_sign_file"] = "署名提出！",
            ["tray_default"] = "提出トレイ",
            ["toast_filed_in_tray"] = "調書を「{0}」提出トレイへ納めました。",
            ["toast_booklet_locked"] = "押印する前に『百物語の終焔』を結びまで読み終えてください。",
            ["toast_stamp_first"] = "提出トレイへ入れる前に、調書へ分類印を押してください。",
            ["desk_files"] = "未決 ({0})",
            ["toast_file_open_first"] = "次の案件を取る前に、開いている調書を提出してください。",
            ["desk_clock_out"] = "退勤",
            ["desk_clock_in"] = "出勤",
            ["toast_finish_remaining"] = "残り {0} 件の調書をすべて提出するまで退勤できません。",
            ["desk_integrity"] = "記録保全",
            ["desk_integrity_minus"] = "保全 -1",
            ["desk_grievance"] = "民衆不満 {0}/{1}",
            ["desk_demoted"] = "降格 · 各件{0}箇所迄",
            ["desk_conflict_badge"] = "証拠矛盾",
            ["desk_conflict_short"] = "矛盾",
            ["desk_empty_stack"] = "左側の【未決束】をクリックして\n次の案件を机上へ置いてください。",
            ["desk_empty_done"] = "本日の調書はすべて提出済みです。\n左下の【退勤カード】を押して業務を終了してください。",

            // Tutorial 6 steps
            ["tut_header"] = "新人研修 · 段階 {0}/6",
            ["tut_step1"] = "訓令板の赤字だけが通用する真実です。左の【未決】をクリックして最初の案件を開いてください。",
            ["tut_step_conflict"] = "強調された一節が「{0}」と矛盾します。【墨消】（保全消費）するか、矛盾のない印を選んでください。",
            ["tut_step2"] = "提出は二手順：押印してから署名。右の木印に重ねて矛盾を確認し、右下の【規則】も開いてみましょう。",
            ["tut_step3"] = "押印してから署名。右の木印を選びます——矛盾する分類を強行する場合は、先に該当箇所を墨消してください。",
            ["tut_step4"] = "矛盾は解消されました！紙面をクリックして「{0}」を押印してください。",
            ["tut_step5"] = "【署名・提出】（または上部の提出トレイ）で確定します。署名発効後の訂正はできません。",
            ["tut_step6"] = "当番完了！左下の【退勤カード】をクリックして夕方の復命書を確認しましょう。",

            // Standard Dossier & Booklet
            ["dossier_followup"] = "分類破綻 · 続報",
            ["dossier_casefile"] = "事案調書 · {0}",
            ["dossier_main_file"] = "本調書",
            ["dossier_field_note"] = "現地覚書",
            ["dossier_brush_on"] = "墨筆：入",
            ["dossier_sumi_brush"] = "墨筆",
            ["dossier_report_summary"] = "事案要旨",
            ["dossier_recorded_testimony"] = "記載証言（押印により確定）",
            ["dossier_removed_record"] = "抹消  記録から削除",
            ["dossier_passage_n"] = "証言 {0}",
            ["dossier_redact"] = "墨消",
            ["dossier_limit"] = "上限到達",
            ["toast_demotion_limit"] = "降格制限：調書1件につき墨消は最大 {0} 箇所までです。",
            ["toast_passage_redacted"] = "該当証言を永久抹消しました（記録保全 -1）。",
            ["dossier_restored_fallback"] = "復元 · 監査により復元",
            ["dossier_conflict_footer"] = "証拠矛盾 · 証言が「{0}」と矛盾します（{1} 箇所）。強調部分を墨消すると押印可能です。",
            ["dossier_sign_file"] = "署名・提出 ->",
            ["toast_signed_filed"] = "署名・提出完了（署名発効）。",
            ["dossier_footer_idle"] = "右の木印にカーソルを重ねて矛盾を確認するか、【墨消】で証言を抹消できます。",
            ["dossier_footer_ready"] = "準備完了：{0}（{1}）— 紙面をクリックして押印！",
            ["dossier_block_msg"] = "証拠矛盾 · 紙面の証拠が「{0}」と一致しません。矛盾箇所を先に墨消してください。",

            ["booklet_header"] = "対話冊子 · {0}",
            ["booklet_default_scene"] = "江戸、1776年",
            ["booklet_replay"] = "読み直す",
            ["booklet_inspect"] = "拡大 ↗",
            ["booklet_later_echo"] = "— 後世の反響 —",
            ["booklet_hist_note_prefix"] = "【歴史家注記】",
            ["booklet_hide_note"] = "注記を閉じる",
            ["booklet_source_note"] = "出典注記",
            ["booklet_stamped"] = "押印済：{0}",
            ["booklet_epilogue_prompt"] = "結びに到達しました！右の木印を取り、冊子の任意の場所へ押印してから提出してください。",

            // Rules Sheet
            ["rules_tab_open"] = "規\n則\n>",
            ["rules_tab_closed"] = "<\n規\n則",
            ["rules_directives"] = "{0} 訓令要項（{1}）",

            // Evening Returns
            ["returns_header"] = "夕方の復命書 · {0}（{1}/{2}）",
            ["returns_sec_action"] = "具申された処置",
            ["returns_sec_conseq"] = "推定される帰結",
            ["returns_sec_omitted"] = "公文書が抜け落としたもの",
            ["returns_sec_note"] = "歴史家注記",
            ["returns_hide_note"] = "歴史家注記を閉じる",
            ["returns_show_note"] = "歴史家注記",
            ["returns_proceed"] = "次へ進む ->",
            ["returns_next"] = "次の復命書 ->",

            // Bombshell
            ["bombshell_header"] = "緊急至急報 · 中村課長",
            ["bombshell_intro"] = "提出された調書の中に、現行法制の政治的禁線に触れた案件があります：",
            ["bombshell_rework"] = "当日業務をやり直す",
            ["bombshell_stand"] = "記録を維持する",

            // Hearing Mode B
            ["hearing_hist_note"] = "歴史家注記",
            ["hearing_sign_card"] = "署名カード",
            ["hearing_sign_warn"] = "署名と同時に発効します。\n（署名発効）",
            ["hearing_signed_stamp"] = "署名済\n（署名発効）",
            ["hearing_brush_prompt"] = "（ここに筆で\n署名）",
            ["hearing_sealed_note"] = "記録は封緘されました。\n墨消は確定済みです。",
            ["hearing_continue"] = "次へ ->",
            ["hearing_sign_commit"] = "署名・確定",
            ["hearing_sign_hint"] = "署名前に必要な墨消を終えてください。署名後の変更は不可です。",
            ["hearing_default_title"] = "請願調書",
            ["hearing_instruction"] = "証言を【採録】して記録に残す（民心）か、墨筆で永久【墨消】する（服従）かを選んでください。",
            ["hearing_passage_removed"] = "証言 {0} · 抹消 記録から削除（服従 +1）",
            ["hearing_passage_restored"] = "証言 {0} · 復元 監査復元",
            ["hearing_passage_admitted"] = "証言 {0} · 承認 採録済",
            ["hearing_passage_pending"] = "証言 {0} · 未確定",
            ["hearing_admitted_btn"] = "採録済",
            ["hearing_admit_btn"] = "採録",
            ["hearing_redact_btn"] = "墨消",
            ["hearing_admit_react"] = "ありがとうございます、書記様。せめてその言葉だけでも記録に残りますね。",
            ["hearing_brush_on"] = "筆 墨筆",
            ["hearing_brush_off"] = "筆 休止",
            ["hearing_undo"] = "戻 取消",
            ["hearing_closing_redacted_fallback"] = "署名により記録は閉じられました。抹消された文言は台帳に入りません。",
            ["hearing_closing_unredacted_fallback"] = "証人の言葉はそのまま残され、記録は閉じられました。",

            // Era Complete
            ["done_header"] = "{0} 完了  ·  {1}",
            ["done_summary"] = "{2}（{3}）のもと、調書 {0} 件を提出し、聴聞 {1} 件に署名しました。",
            ["done_standing_after"] = "{0} 終了時の事務局評価",
            ["axis_obedience"] = "本省服従度",
            ["axis_obedience_sub"] = "布告の徹底および敏感な証言の抹消",
            ["axis_sympathy"] = "地域信頼",
            ["axis_sympathy_sub"] = "地域の訴えを聞き届け請願を保全",
            ["axis_archive"] = "民俗アーカイブ",
            ["axis_archive_sub"] = "語り手・地名・異伝を損なわず記録",
            ["axis_delta_pos"] = "今期 +{0}",
            ["axis_delta_neg"] = "今期 {0}",
            ["axis_delta_zero"] = "今期 0",
            ["axis_total_fmt"] = "累計：{0}  （{1}）",
            ["done_trajectory"] = "現在の結末傾向：{0}",
            ["done_next_hint"] = "明治法制が次の時代へ移ると、かつての押印が続報として机上へ戻ることがあります。",
            ["done_final_hint"] = "最終業務が完了しました。1912年アーカイブ台帳で地元の実情と公記録を比較してください。",
            ["btn_title_screen"] = "タイトルへ",
            ["done_proceed_to"] = "{0} へ進む ->",
            ["done_view_ending"] = "1912年の結末へ ->",

            // Punishment Layer
            ["review_demotion_fallback"] = "人事考課 · 降格処分（降格）",
            ["review_reprimand_fallback"] = "人事考課 · 初回戒告（人事考課）",
            ["review_strike_badge"] = "警告 {0}/3  ·  今期服従率：{1}%（基準：{2}%）",
            ["review_memo_header"] = "東京府人事課 · 考課通達",
            ["review_demotion_body_fallback"] = "「{dossierTitle}」にて分類不適合が繰り返されました。",
            ["review_reprimand_body_fallback"] = "「{dossierTitle}」にて分類不適合が指摘されました。",
            ["review_demotion_flavor_fallback"] = "調書1件あたりの墨消上限が1回減少します。",
            ["review_reprimand_flavor_fallback"] = "次回も基準を下回れば転属となります。（転属警告）",
            ["review_ack_btn"] = "確認して評価を見る ->",
            ["review_recent_fallback"] = "直近の提出調書",

            ["petition_title_fallback"] = "門前請願（門前請願）",
            ["petition_crowd_banner"] = "民衆不満が限界に到達（{0}/{1}） · 撤去された位牌と墨消写しを掲げる住民たち",
            ["petition_body_fallback"] = "庁舎の門前に群衆が詰めかけ、直近の処分撤回を求めています。",
            ["petition_cap_label_fallback"] = "譲歩する — 直近の調書を取り下げる",
            ["petition_cap_effect_fallback"] = "直近の調書を最大3件差し戻し、本省服従度が低下します。",
            ["petition_hold_label_fallback"] = "強硬貫徹 — 門を閉ざす",
            ["petition_hold_effect_fallback"] = "地域信頼が底を打ち、結末は「従順なる索引」に固定され、以後の聴聞は中止されます。",
            ["petition_capitulate_btn"] = "譲歩する",
            ["petition_hold_btn"] = "強硬貫徹",
            ["toast_capitulate"] = "直近の調書を未決束へ差し戻しました（服従 -{0}）。",
            ["toast_hold_firm"] = "門を閉ざしました。以後、証人が聴聞に訪れることはありません。",

            ["audit_title_fallback"] = "監察官・抹消監査（抹消監査）",
            ["audit_body_fallback"] = "監察官が過度な墨消を監査し、3箇所の証言を朱筆で復元しました。",
            ["audit_restored_hdr"] = "復元された証言（復元）  ·  服従度減点：-{0}",
            ["audit_item_fmt"] = "• 証言 [{0}] — 墨塗りを解除し、朱筆で「復元」と付記。\n",
            ["audit_item_fallback"] = "• 直近3箇所の証言が朱筆傍注（復元）とともに戻されました。",
            ["audit_return_btn"] = "机務へ戻る ->",

            // Endings & Archive Ledger
            ["ending_dismissal_title"] = "免職",
            ["ending_dismissal_subtitle"] = "免職処分（免職）",
            ["ending_dismissal_summary"] = "三度の考課不適合により任期は打ち切られた。その日の午後には後任の書記が同じ席に座っていた。",
            ["ending_dismissal_epilogue"] = "三度連続の考課失格により、貴殿の人事簿は封じられた。格子越しに眺めると、後任の書記が同じ木机に向かい、同じ調書を開いていた。\n\n彼の筆数は、貴殿よりずっと少なかった。",
            ["ending_obedient_title"] = "従順なる索引",
            ["ending_obedient_summary"] = "本省は整然とした索引を称賛する。だが僧侶の名を探す遺族が辿り着くのは、庁舎が取締り対象とした分類見出しだけである。",
            ["ending_obedient_locked_summary"] = "本省は整然とした索引を称賛する。庁舎の門を閉ざして以来、分類見出しに異議を唱えに戻る証人は二度と現れなかった。",
            ["ending_sympathetic_title"] = "寄り添う台帳",
            ["ending_sympathetic_summary"] = "人々は誰が自分たちの訴えを聞いたかを覚えている。転任の辞令が下ったとき、後任者は人名と未決の請願書で溢れた引き出しを引き継ぐ。",
            ["ending_folklore_title"] = "期せずして成った民俗アーカイブ",
            ["ending_folklore_summary"] = "一庁舎の索引が、語り手・地名・異伝の集成へと育った。後世の読者は、同じ一夜をめぐる二つの語りを並べて読むことができる。",

            ["epilogue_obedient"] =
                "明治45年（1912年）6月。最後の硯が、一点の曇りもない府庁台帳の上で乾く。廃寺令も祈祷師取締りも医療照会も、すべて東京が求めた見出しの下に整然と収められた。\n\n" +
                "内務省はその規律を称え、貴殿の机を近代的秩序の模範として顕彰する。だが都の外では、祖母の位牌や請願の誓い、村の祈祷師の名を求めて頁を繰る家族が見つけるのは、乾いた禁止通達ばかりである。\n\n" +
                "貴殿の索引は、分類そのものが国を統治し得ることを証明した——誰の声を紙面から締め出すかを決めることによって。",
            ["epilogue_sympathetic"] =
                "明治45年（1912年）6月。朝の郵便で転任辞令が届く。上席の審査官は、貴殿の調書が国の訓令というより地方からの陳情書のように読めると苦言を呈した。\n\n" +
                "机を片づける間も、相模、平塚、島根から手紙が届き続ける——名前を墨消せず残してくれた書記を忘れない参詣者や親族、語り手たちからの便りだ。後任者は請願と未完の照会で溢れた引き出しを受け継ぐことになる。\n\n" +
                "本省は書記を異動させることができても、貴殿が消すことを拒んだ人々は書架の頁に刻まれ続けている。",
            ["epilogue_folklore"] =
                "明治45年（1912年）6月。四十年にわたり移り変わった明治の布告が、一冊に綴じられて机上に置かれている。ある法令が取締りを求め、別の法令が登録を求めたその場で、貴殿は公印の傍らに語り手の名と地名、そして異伝を書き留め続けた。\n\n" +
                "意図せずして、府庁の調書はまったく新しい何か——生きた習俗のアーカイブへと姿を変えた。それは明治の妖怪取締りから近代民俗学への転回を映している。後世の読者は、官庁の布告と浮世絵版画、村の伝承を並べて見比べることができる。\n\n" +
                "どれほど整った枠組みも、常に何かを枠の外へ残す——だが貴殿の頁は、それを開くすべての人に「何が省かれたのか」を探すよう促し続ける。",

            ["ending_early_term"] = "任期途中終了 · {0}",
            ["ending_1912_hdr"] = "1912年エピローグ  ·  {0}",
            ["ending_status_dismissed"] = "免職 · 警告 3/3",
            ["ending_status_full"] = "全任期満了（1869–1912）",
            ["ending_status_partial"] = "一部任期記録",
            ["axis_short_obedience"] = "服従：{0}",
            ["axis_short_sympathy"] = "信頼：{0}",
            ["axis_short_archive"] = "記録：{0}",
            ["ending_footer_note"] = "HIST 169 の史料に基づく架空の明治エピローグ。",
            ["ending_label"] = "結末：{0}",
            ["btn_ledger"] = "1912年アーカイブ台帳 ->",
            ["btn_credits"] = "謝辞・クレジット ->",

            ["ledger_header"] = "1912年アーカイブ台帳  ·  {0}",
            ["ledger_badge_dismissed"] = "途中免職（免職）",
            ["ledger_badge_full"] = "全任期満了（1869–1912）",
            ["ledger_badge_partial"] = "一部任期記録",
            ["ledger_badge_line"] = "{0}  ·  結末：{1}",
            ["ledger_col_left"] = "現地で起きたこと（証拠と証言）",
            ["ledger_col_right"] = "事務局の記録が残したもの・消したもの",
            ["ledger_stamped"] = "押印：{0}",
            ["ledger_erased"] = "（{0} 箇所抹消）",
            ["ledger_unredacted"] = "（無修正）",
            ["ledger_action_line"] = "\n処置：{0}",
            ["ledger_omitted_line"] = "\n脱落：{0}",
            ["ledger_hearing_left"] = "【聴聞 · {0}】\n{1}",
            ["ledger_hearing_right"] = "署名済記録（署名発効）\n全 {1} 箇所中 {0} 箇所を墨消し、{2} 箇所を台帳へ残存。",
            ["btn_back_epilogue"] = "<- 1912年エピローグ",
            ["btn_new_career"] = "新しく任期を始める（1870）",

            // Acknowledgements & Credits
            ["credits_header"] = "神鬼行  ·  謝辞・クレジット",
            ["credits_designer"] = "企画・制作：MICHAEL YAO",
            ["credits_inst_body"] =
                "HIST 169 最終プロジェクト\n\n" +
                "特別謝辞：\n" +
                "ポモナ大学（Pomona College） & ハーベイ・マッド大学（Harvey Mudd College）\n\n" +
                "本歴史ゲーム制作プロジェクトをご支援くださった担当教員、履修生の皆様、そしてクレアモント大学群コミュニティに心より御礼申し上げます。",
            ["credits_refs_hdr"] = "デザイン参照・所蔵機関・使用ツール",
            ["credits_refs_body"] =
                "• 机務デザイン・図版閲覧参照：テキサス大学オースティン校 JapanLab —『The Censor's Desk』『Ready, Set, Yokohama!』\n" +
                "• 架空庁舎設定の着想：藍本松 —『怪物事変』（Kemono Jihen）\n" +
                "• 歴史研究文献：Josephson, Ketelaar, Williams, Foster, Walthall, 柳田國男, McMullin, Burns\n" +
                "• パブリックドメイン図版：メトロポリタン美術館、米国議会図書館、国立国会図書館、アムステルダム国立美術館、国文学研究資料館、岡山県立図書館\n" +
                "• フォント：Jersey 20 (SIL OFL)、Fusion Pixel 12px (SIL OFL)、Tinos (SIL OFL)\n" +
                "• 『神鬼行：怪異事務局』をプレイしていただきありがとうございました。",
            ["btn_back_ledger"] = "<- 1912年アーカイブ台帳",

            // Lightbox Modal
            ["lightbox_header"] = "歴史史料と歴史家注記",
            ["lightbox_close"] = "閉じる",
            ["lightbox_print_record"] = "図版書誌",
            ["lightbox_artist"] = "作者：{0}",
            ["lightbox_institution"] = "所蔵機関：{0}",
            ["lightbox_accession"] = "所蔵番号：{0}",
            ["lightbox_license"] = "ライセンス：{0}",
            ["lightbox_hist_note"] = "歴史家注記",
            ["lightbox_citation"] = "出典"
        };
    }
}
