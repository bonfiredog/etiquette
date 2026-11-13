using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace UnityTracery {
  /// <summary>
  /// A static class containing all of the built-in ("universal") modifiers that can be applied.
  /// All string handling is culture-invariant and tolerant of null/empty input and of
  /// Capitalized / ALL-CAPS input.
  /// </summary>
  static class Modifiers {

    // -------------------------------------------------------------------------
    // Data
    // -------------------------------------------------------------------------

    /// <summary>
    /// Capitalizes any lowercase letter that is not preceded by a letter, digit or apostrophe.
    /// ("don't stop" → "Don't Stop", "well-known" → "Well-Known", "\"hello\"" → "\"Hello\"")
    /// </summary>
    private static readonly Regex title_case_regex = new Regex(@"(?<![\p{L}\p{N}'’])\p{Ll}");

    /// <summary>Punctuation after which Comma will not add another comma.</summary>
    private const string sentence_punctuation = ",.!?;:";

    /// <summary>Irregular simple past tense forms. Checked before the rules in PastTense.</summary>
    private static readonly Dictionary<string, string> irregular_past =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) {
          { "be", "was" }, { "have", "had" }, { "do", "did" }, { "go", "went" }, { "say", "said" },
          { "make", "made" }, { "take", "took" }, { "see", "saw" }, { "come", "came" }, { "know", "knew" },
          { "get", "got" }, { "give", "gave" }, { "find", "found" }, { "run", "ran" }, { "eat", "ate" },
          { "sit", "sat" }, { "fly", "flew" }, { "sing", "sang" }, { "swim", "swam" }, { "write", "wrote" },
          { "begin", "began" }, { "break", "broke" }, { "bring", "brought" }, { "buy", "bought" },
          { "catch", "caught" }, { "choose", "chose" }, { "draw", "drew" }, { "drink", "drank" },
          { "drive", "drove" }, { "fall", "fell" }, { "feel", "felt" }, { "fight", "fought" },
          { "forget", "forgot" }, { "grow", "grew" }, { "hear", "heard" }, { "hide", "hid" },
          { "hold", "held" }, { "keep", "kept" }, { "leave", "left" }, { "lose", "lost" },
          { "meet", "met" }, { "pay", "paid" }, { "ride", "rode" }, { "rise", "rose" },
          { "sell", "sold" }, { "send", "sent" }, { "shake", "shook" }, { "shoot", "shot" },
          { "sleep", "slept" }, { "speak", "spoke" }, { "stand", "stood" }, { "steal", "stole" },
          { "swear", "swore" }, { "sweep", "swept" }, { "teach", "taught" }, { "tell", "told" },
          { "think", "thought" }, { "throw", "threw" }, { "understand", "understood" },
          { "wake", "woke" }, { "wear", "wore" }, { "win", "won" }, { "bite", "bit" },
          { "blow", "blew" }, { "build", "built" }, { "cut", "cut" }, { "put", "put" },
          { "hit", "hit" }, { "let", "let" }, { "set", "set" }, { "shut", "shut" },
          { "read", "read" }, { "hurt", "hurt" }, { "cost", "cost" }, { "spread", "spread" },
          { "quit", "quit" }, { "lay", "laid" }, { "lead", "led" }, { "slide", "slid" },
          { "spin", "spun" }, { "stick", "stuck" }, { "strike", "struck" }, { "sting", "stung" },
          { "swing", "swung" }, { "tear", "tore" }, { "dig", "dug" }, { "feed", "fed" },
          { "flee", "fled" }, { "lend", "lent" }, { "bend", "bent" }, { "spend", "spent" },
          { "bleed", "bled" }, { "breed", "bred" }, { "seek", "sought" }, { "sink", "sank" },
          { "spring", "sprang" }, { "ring", "rang" }, { "shrink", "shrank" }, { "forgive", "forgave" },
          { "become", "became" }, { "arise", "arose" }, { "bear", "bore" }, { "beat", "beat" },
          { "deal", "dealt" }, { "freeze", "froze" }, { "grind", "ground" }, { "mean", "meant" },
        };

    /// <summary>Irregular 3rd-person-singular present tense forms. Checked before the rules.</summary>
    private static readonly Dictionary<string, string> irregular_present_tense =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) {
          { "be",   "is"   },
          { "have", "has"  },
          { "do",   "does" },
        };

    /// <summary>
    /// Irregular plural forms, including Latin/Greek-origin words and invariant plurals.
    /// Looked up against the LAST word of the input, so "wise old man" → "wise old men".
    /// (Stadium, aquarium, referendum, focus and medium are deliberately omitted: modern English
    /// usually treats them as regular. Add them back if you prefer the Latin forms.)
    /// </summary>
    private static readonly Dictionary<string, string> irregular_plurals =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) {
          // True irregulars
          { "goose", "geese" }, { "mouse", "mice" }, { "louse", "lice" }, { "man", "men" },
          { "woman", "women" }, { "child", "children" }, { "foot", "feet" }, { "tooth", "teeth" },
          { "ox", "oxen" }, { "person", "people" },
          // Latin/Greek -us → -i (and a few -us → -a)
          { "cactus", "cacti" }, { "fungus", "fungi" }, { "nucleus", "nuclei" },
          { "syllabus", "syllabi" }, { "alumnus", "alumni" }, { "radius", "radii" },
          { "stimulus", "stimuli" }, { "calculus", "calculi" }, { "gladius", "gladii" },
          { "genus", "genera" }, { "corpus", "corpora" },
          // Latin/Greek -um → -a
          { "datum", "data" }, { "millennium", "millennia" }, { "bacterium", "bacteria" },
          { "curriculum", "curricula" }, { "erratum", "errata" }, { "stratum", "strata" },
          { "symposium", "symposia" }, { "memorandum", "memoranda" }, { "addendum", "addenda" },
          { "corrigendum", "corrigenda" },
          // Latin/Greek -on → -a
          { "phenomenon", "phenomena" }, { "criterion", "criteria" }, { "automaton", "automata" },
          // Latin/Greek -is → -es
          { "analysis", "analyses" }, { "ellipsis", "ellipses" }, { "oasis", "oases" },
          { "thesis", "theses" }, { "crisis", "crises" }, { "basis", "bases" }, { "axis", "axes" },
          { "diagnosis", "diagnoses" }, { "hypothesis", "hypotheses" },
          { "parenthesis", "parentheses" }, { "synopsis", "synopses" },
          // Latin -ex/-ix → -ices, -a → -ae
          { "vertex", "vertices" }, { "matrix", "matrices" }, { "larva", "larvae" },
          { "alumna", "alumnae" }, { "vertebra", "vertebrae" },
          // Invariant
          { "sheep", "sheep" }, { "deer", "deer" }, { "fish", "fish" }, { "moose", "moose" },
          { "species", "species" }, { "series", "series" }, { "aircraft", "aircraft" },
          { "bison", "bison" }, { "swine", "swine" }, { "trout", "trout" }, { "salmon", "salmon" },
          { "offspring", "offspring" },
          // -o words that take -oes rather than -os
          { "hero", "heroes" }, { "potato", "potatoes" }, { "tomato", "tomatoes" },
          { "echo", "echoes" }, { "torpedo", "torpedoes" }, { "veto", "vetoes" },
          { "volcano", "volcanoes" }, { "cargo", "cargoes" },
        };

    /// <summary>Words ending in "man" that are NOT plurals-in-"men" (human → humans).</summary>
    private static readonly string[] not_men = {
      "human", "german", "roman", "norman", "shaman", "talisman", "ottoman",
      "caiman", "cayman", "brahman", "pullman", "desman",
    };

    /// <summary>f/fe endings that become -ves in the plural (leaf → leaves, knife → knives).</summary>
    private static readonly string[] ves_endings = {
      "leaf", "loaf", "half", "calf", "wolf", "elf", "sheaf", "thief", "scarf", "hoof",
      "wharf", "dwarf", "knife", "life", "wife",
    };

    /// <summary>Words ending in "ch" where the ch is a /k/ sound (stomach → stomachs).</summary>
    private static readonly string[] k_sound_ch = {
      "stomach", "monarch", "epoch", "eunuch", "loch", "anarch", "oligarch", "tetrarch",
      "patriarch", "matriarch", "hierarch", "tech", "mech", "czech",
    };

    /// <summary>Words ending in -e that keep the e before -ing (singe → singeing).</summary>
    private static readonly HashSet<string> keeps_final_e =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
          "singe", "tinge", "twinge", "swinge", "binge", "hinge",
        };

    /// <summary>
    /// Multi-syllable CVC words whose FINAL syllable is stressed, so they double the final
    /// consonant (begin → beginning). Single-syllable words don't need to be listed.
    /// </summary>
    private static readonly HashSet<string> stressed_final =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
          "begin", "beset", "upset", "forget", "forbid", "regret", "admit", "commit", "omit",
          "emit", "permit", "submit", "transmit", "remit", "refer", "prefer", "defer", "infer",
          "confer", "transfer", "occur", "incur", "concur", "recur", "deter", "demur", "abhor",
          "compel", "expel", "impel", "propel", "repel", "rebel", "control", "patrol", "excel",
          "extol", "annul", "allot", "equip", "acquit", "embed", "rebut", "refit", "outfit",
          "format", "program", "diagram", "kidnap", "handicap", "sidestep", "babysit", "wiretap",
        };

    /// <summary>Prefixes that don't change the stress of a single-syllable stem (rerun, unplug).</summary>
    private static readonly string[] doubling_prefixes = { "re", "un", "up", "out", "over", "under", "mis" };

    // Article data
    private static readonly string[] silent_h_starts = { "hour", "honest", "honor", "honour", "heir", "hors" };
    private static readonly string[] vowel_sound_u_starts = { "unim", "unin", "unid", "unir" };
    private static readonly string[] consonant_sound_starts = {
      "uni", "unanim", "use", "usu", "usa", "uti", "ute", "uto", "uku", "uran", "ubiq", "ufo",
      "eu", "ewe", "ouija",
    };

    /// <summary>Letters whose spoken NAME starts with a vowel sound (an F, an H, an M, an X...).</summary>
    private const string vowel_sound_letters = "aefhilmnorsx";

    // -------------------------------------------------------------------------
    // Public modifiers
    // -------------------------------------------------------------------------

    /// <summary>
    /// Prefixes the string with 'a' or 'an' as appropriate.
    /// Handles silent h (an hour), "yoo" sounds (a unicorn, a European), "wun" (a one-off),
    /// numbers (an 8, an 11, a 9), acronyms and single letters (an MRI, a UFO, an X-ray).
    /// Note: ALL-CAPS tokens of 2–4 letters are treated as acronyms, so "an HERO" is possible
    /// if you shout the word before applying .a — apply .a first, then .allCaps.
    /// </summary>
    public static string Article(string str) {
      if (string.IsNullOrEmpty(str)) return str;

      // Skip leading quotes, brackets, etc.
      int start = 0;
      while (start < str.Length && !char.IsLetterOrDigit(str[start])) start++;
      if (start >= str.Length) return "a " + str;

      // First token: up to whitespace or hyphen ("X-ray" → "X", "one-eyed" → "one").
      int end = start;
      while (end < str.Length && !char.IsWhiteSpace(str[end]) && str[end] != '-') end++;
      string token = str.Substring(start, end - start);
      string lower = token.ToLowerInvariant();

      // Numbers
      if (char.IsDigit(token[0])) {
        var digits = new StringBuilder();
        foreach (char c in token) {
          if (char.IsDigit(c)) digits.Append(c);
          else if (c == ',') continue;
          else break;
        }
        string num = digits.ToString();
        if (num[0] == '8') return "an " + str;                                   // eight, eighty, eight hundred
        if ((num.StartsWith("11", StringComparison.Ordinal) || num.StartsWith("18", StringComparison.Ordinal))
            && num.Length % 3 == 2)
          return "an " + str;                                                    // eleven, eighteen thousand
        return "a " + str;
      }

      // Single letters (a T-shirt, an X-ray, an F)
      if (token.Length == 1 && char.IsLetter(token[0]))
        return (vowel_sound_letters.IndexOf(lower[0]) >= 0 ? "an " : "a ") + str;

      // Short ALL-CAPS tokens are acronyms read letter by letter (an MRI, an FBI, a UFO)
      if (token.Length <= 4 && IsAllCaps(token) && IsAllLetters(token))
        return (vowel_sound_letters.IndexOf(lower[0]) >= 0 ? "an " : "a ") + str;

      if (lower == "one" || lower == "once") return "a " + str;
      if (StartsWithAny(lower, silent_h_starts)) return "an " + str;
      if (StartsWithAny(lower, vowel_sound_u_starts)) return "an " + str;        // an uninteresting...
      if (StartsWithAny(lower, consonant_sound_starts)) return "a " + str;       // a unicorn, a European
      return IsVowel(lower[0]) ? "an " + str : "a " + str;
    }

    /// <summary>
    /// Replaces all s with zzz, like how bees speak (S → Zzz, or ZZZ in all-caps text).
    /// </summary>
    public static string BeeSpeak(string str) {
      if (string.IsNullOrEmpty(str)) return str;
      var sb = new StringBuilder(str.Length + 8);
      for (int i = 0; i < str.Length; i++) {
        char c = str[i];
        if (c == 's') {
          sb.Append("zzz");
        } else if (c == 'S') {
          bool shouting = (i + 1 < str.Length && char.IsUpper(str[i + 1]))
                       || (i > 0 && char.IsUpper(str[i - 1]));
          sb.Append(shouting ? "ZZZ" : "Zzz");
        } else {
          sb.Append(c);
        }
      }
      return sb.ToString();
    }

    /// <summary>
    /// Capitalizes the first character of the string.
    /// </summary>
    public static string Capitalize(string str) {
      if (string.IsNullOrEmpty(str)) return str;
      return char.ToUpperInvariant(str[0]) + str.Substring(1);
    }

    /// <summary>
    /// Converts the entire string to uppercase (culture-invariant).
    /// Note: stock Tracery's capitalizeAll capitalizes the first letter of every word; that
    /// behaviour is available here as TitleCase.
    /// </summary>
    public static string CapitalizeAll(string str) {
      return string.IsNullOrEmpty(str) ? str : str.ToUpperInvariant();
    }

    /// <summary>
    /// Converts the entire string to uppercase (ALL CAPS), culture-invariant.
    /// </summary>
    public static string AllCaps(string str) {
      return string.IsNullOrEmpty(str) ? str : str.ToUpperInvariant();
    }

    /// <summary>
    /// Places a comma after the string unless it already ends with sentence punctuation.
    /// </summary>
    public static string Comma(string str) {
      if (string.IsNullOrEmpty(str)) return ",";
      return sentence_punctuation.IndexOf(str[str.Length - 1]) >= 0 ? str : str + ",";
    }

    /// <summary>
    /// Wraps the given string in double-quotes.
    /// </summary>
    public static string InQuotes(string str) {
      return "\"" + str + "\"";
    }

    /// <summary>
    /// Converts a verb to its simple past tense. Only the first word is changed
    /// ("go home" → "went home").
    ///
    /// Handles:
    ///   irregulars     → went, ate, saw, ...        (checked first)
    ///   consonant + y  → -ied    (carry → carried)
    ///   vowel + y      → -ed     (play → played)
    ///   silent e       → -d      (type → typed)
    ///   CVC            → double  (stop → stopped, begin → began handled as irregular)
    ///   -c             → -cked   (panic → panicked)
    ///   default        → -ed
    /// </summary>
    public static string PastTense(string str) {
      if (string.IsNullOrEmpty(str)) return str;
      SplitFirstWord(str, out var word, out var rest);

      if (irregular_past.TryGetValue(word, out var irregular))
        return MatchCase(word, irregular) + rest;

      string lower = word.ToLowerInvariant();
      char last = lower[lower.Length - 1];

      if (last == 'e')
        return word + Sfx(word, "d") + rest;

      if (ConsonantY(lower))
        return word.Substring(0, word.Length - 1) + Sfx(word, "ied") + rest;

      return StemForVowelSuffix(word) + Sfx(word, "ed") + rest;
    }

    /// <summary>
    /// Converts a verb to its 3rd-person-singular present tense form
    /// (the "he/she/it ___s" form). Only the first word is changed.
    ///
    /// Handles:
    ///   irregulars     → be → is, have → has, do → does
    ///   consonant + y  → -ies    (carry → carries)
    ///   vowel + y      → -s      (play → plays)
    ///   s, x           → -es     (pass → passes, fix → fixes)
    ///   z              → -zes / -es  (quiz → quizzes, buzz → buzzes)
    ///   ch, sh         → -es     (watch → watches)
    ///   consonant + o  → -es     (go → goes, echo → echoes)
    ///   vowel + o      → -s      (zoo → zoos)
    ///   default        → -s
    /// </summary>
    public static string PresentTense(string str) {
      if (string.IsNullOrEmpty(str)) return str;
      SplitFirstWord(str, out var word, out var rest);

      if (irregular_present_tense.TryGetValue(word, out var irregular))
        return MatchCase(word, irregular) + rest;

      return AddS(word, false) + rest;
    }

    /// <summary>
    /// Pluralises the given string. The last word is inflected ("wise old man" → "wise old men").
    ///
    /// Order of checks:
    ///   1. irregular lookup table (last word)
    ///   2. compounds: -child → -children, -man → -men (except human, german, roman, ...)
    ///   3. rules:
    ///      consonant + y  → -ies       (harpy → harpies)
    ///      vowel + y      → -s         (ray → rays)
    ///      s, x           → -es        (boss → bosses, fox → foxes)
    ///      ch, sh         → -es        (branch → branches)
    ///      k-sound ch     → -s         (stomach → stomachs)
    ///      CVC -z         → -zzes      (quiz → quizzes, fez → fezzes)
    ///      other -z       → -es        (buzz → buzzes, topaz → topazes)
    ///      -ff            → -s         (staff → staffs)
    ///      -f / -fe       → -ves       ONLY for a known list (leaf, wolf, knife, ...)
    ///      default        → -s         (roof → roofs, giraffe → giraffes)
    /// </summary>
    public static string Pluralize(string str) {
      if (string.IsNullOrEmpty(str)) return str;

      int sp = str.LastIndexOf(' ');
      string head = sp >= 0 ? str.Substring(0, sp + 1) : "";
      string word = sp >= 0 ? str.Substring(sp + 1) : str;
      if (word.Length == 0) return str;

      if (irregular_plurals.TryGetValue(word, out var irregular))
        return head + MatchCase(word, irregular);

      string lower = word.ToLowerInvariant();

      if (lower.EndsWith("child", StringComparison.Ordinal))
        return head + word + Sfx(word, "ren");

      if (lower.EndsWith("man", StringComparison.Ordinal) && !EndsWithAny(lower, not_men))
        return head + word.Substring(0, word.Length - 2) + Sfx(word, "en");

      return head + AddS(word, true);
    }

    /// <summary>
    /// Appends the English possessive to the given string.
    ///
    ///   ends with s (not ss) → +'    (the dogs → the dogs')
    ///   default              → +'s   (wolf → wolf's, boss → boss's, children → children's)
    ///
    /// This does not split on the first space: the possessive attaches to the end of a whole
    /// noun phrase (the King of Spain → the King of Spain's).
    /// </summary>
    public static string Poss(string str) {
      if (string.IsNullOrEmpty(str)) return str;

      char last = char.ToLowerInvariant(str[str.Length - 1]);
      char prev = str.Length > 1 ? char.ToLowerInvariant(str[str.Length - 2]) : '\0';

      if (last == 's' && prev != 's')
        return str + "'";

      return str + (IsAllCaps(str) ? "'S" : "'s");
    }

    /// <summary>
    /// Title-cases the given string (first letter of every word).
    /// </summary>
    public static string TitleCase(string str) {
      if (string.IsNullOrEmpty(str)) return str;
      return title_case_regex.Replace(str, m => m.Value.ToUpperInvariant());
    }

    /// <summary>
    /// Converts a verb to its gerund (-ing) form. Only the first word is changed
    /// ("walk home" → "walking home").
    ///
    /// Handles:
    ///   be             → being
    ///   -ie            → -ying      (die → dying, lie → lying)
    ///   -ee/-oe/-ye    → keep e     (see → seeing, hoe → hoeing, dye → dyeing)
    ///   singe, tinge.. → keep e     (singe → singeing)
    ///   other silent e → drop e     (make → making, argue → arguing)
    ///   -c after vowel → -cking     (picnic → picnicking)
    ///   CVC            → doubled    (run → running, quit → quitting)
    ///     • only single-syllable words, or known final-stress words (begin → beginning)
    ///     • never w, x, y or h  (snow → snowing, fix → fixing)
    ///     • visit → visiting, open → opening
    ///   default        → -ing
    /// </summary>
    public static string Gerund(string str) {
      if (string.IsNullOrEmpty(str)) return str;
      SplitFirstWord(str, out var word, out var rest);
      string lower = word.ToLowerInvariant();

      if (lower == "be")
        return word + Sfx(word, "ing") + rest;

      if (lower.Length > 2 && lower.EndsWith("ie", StringComparison.Ordinal))
        return word.Substring(0, word.Length - 2) + Sfx(word, "ying") + rest;

      if (lower.Length > 1 && lower[lower.Length - 1] == 'e') {
        char prev = lower[lower.Length - 2];
        bool keepE = prev == 'e' || prev == 'o' || prev == 'y' || keeps_final_e.Contains(lower);
        return (keepE ? word : word.Substring(0, word.Length - 1)) + Sfx(word, "ing") + rest;
      }

      return StemForVowelSuffix(word) + Sfx(word, "ing") + rest;
    }

    /// <summary>
    /// Converts a verb or adjective to its -er comparative/agent form. Only the first word
    /// is changed.
    ///
    /// Handles:
    ///   -e             → -r         (write → writer, nice → nicer)
    ///   consonant + y  → -ier       (carry → carrier, happy → happier)
    ///   -c after vowel → -cker      (panic → panicker)
    ///   CVC            → doubled    (run → runner, big → bigger; same rules as Gerund)
    ///   default        → -er
    /// </summary>
    public static string Er(string str) {
      if (string.IsNullOrEmpty(str)) return str;
      SplitFirstWord(str, out var word, out var rest);
      string lower = word.ToLowerInvariant();

      if (lower[lower.Length - 1] == 'e')
        return word + Sfx(word, "r") + rest;

      if (ConsonantY(lower))
        return word.Substring(0, word.Length - 1) + Sfx(word, "ier") + rest;

      return StemForVowelSuffix(word) + Sfx(word, "er") + rest;
    }

    // -------------------------------------------------------------------------
    // Private helpers
    // -------------------------------------------------------------------------

    /// <summary>
    /// Returns true if the character is a standard English vowel (a, e, i, o, u), any case.
    /// 'y' is treated as a consonant here.
    /// </summary>
    private static bool IsVowel(char c) {
      switch (char.ToLowerInvariant(c)) {
        case 'a': case 'e': case 'i': case 'o': case 'u': return true;
        default: return false;
      }
    }

    /// <summary>True if the string has no lowercase letters and at least 2 uppercase letters.</summary>
    private static bool IsAllCaps(string s) {
      int upper = 0;
      foreach (char c in s) {
        if (char.IsLower(c)) return false;
        if (char.IsUpper(c)) upper++;
      }
      return upper >= 2;
    }

    private static bool IsAllLetters(string s) {
      foreach (char c in s) if (!char.IsLetter(c)) return false;
      return true;
    }

    /// <summary>Returns the suffix, uppercased if the word is in ALL CAPS (RUN → RUNNING).</summary>
    private static string Sfx(string word, string suffix) {
      return IsAllCaps(word) ? suffix.ToUpperInvariant() : suffix;
    }

    /// <summary>Applies the capitalization of source (Capitalized or ALL CAPS) to result.</summary>
    private static string MatchCase(string source, string result) {
      if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(result)) return result;
      if (IsAllCaps(source)) return result.ToUpperInvariant();
      if (char.IsUpper(source[0])) return char.ToUpperInvariant(result[0]) + result.Substring(1);
      return result;
    }

    /// <summary>Splits off the first space-delimited word; rest keeps its leading space.</summary>
    private static void SplitFirstWord(string str, out string word, out string rest) {
      int i = str.IndexOf(' ');
      if (i > 0) {
        word = str.Substring(0, i);
        rest = str.Substring(i);
      } else {
        word = str;
        rest = "";
      }
    }

    private static bool EndsWithAny(string s, string[] suffixes) {
      foreach (var x in suffixes)
        if (s.EndsWith(x, StringComparison.OrdinalIgnoreCase)) return true;
      return false;
    }

    private static bool StartsWithAny(string s, string[] prefixes) {
      foreach (var p in prefixes)
        if (s.StartsWith(p, StringComparison.Ordinal)) return true;
      return false;
    }

    /// <summary>True for consonant + y (carry) and for -quy (soliloquy); false for vowel + y (play).</summary>
    private static bool ConsonantY(string lower) {
      int n = lower.Length;
      if (n < 2 || lower[n - 1] != 'y') return false;
      char p = lower[n - 2];
      if (!IsVowel(p)) return true;
      return p == 'u' && n >= 3 && lower[n - 3] == 'q';
    }

    /// <summary>Counts vowel groups (y counts as a vowel except at the start). Rough but serviceable.</summary>
    private static int CountSyllables(string word) {
      int count = 0;
      bool inGroup = false;
      for (int i = 0; i < word.Length; i++) {
        char c = char.ToLowerInvariant(word[i]);
        bool v = IsVowel(c) || (c == 'y' && i > 0);
        if (v && !inGroup) count++;
        inGroup = v;
      }
      return count;
    }

    /// <summary>
    /// True if the (lowercase) word ends consonant-vowel-consonant, where the final consonant is
    /// not w/x/y/h and "qu" counts as a consonant (quit, squat).
    /// </summary>
    private static bool EndsWithCVC(string w) {
      int n = w.Length;
      if (n < 3) return false;
      char last = w[n - 1];
      if (IsVowel(last) || "whxy".IndexOf(last) >= 0) return false;
      if (!IsVowel(w[n - 2])) return false;
      char before = w[n - 3];
      bool qu = before == 'u' && n >= 4 && w[n - 4] == 'q';
      return !IsVowel(before) || qu;
    }

    /// <summary>Decides whether the final consonant doubles before a vowel suffix (-ing, -ed, -er).</summary>
    private static bool ShouldDouble(string lower) {
      if (!EndsWithCVC(lower)) return false;
      if (CountSyllables(lower) == 1) return true;       // run, stop, quit, squat
      if (stressed_final.Contains(lower)) return true;   // begin, permit, prefer...

      foreach (var p in doubling_prefixes) {             // rerun, unplug, overlap, upset
        if (lower.Length > p.Length && lower.StartsWith(p, StringComparison.Ordinal)) {
          string stem = lower.Substring(p.Length);
          if (EndsWithCVC(stem) && CountSyllables(stem) == 1) return true;
        }
      }
      return false;
    }

    /// <summary>
    /// Prepares a word for a vowel-initial suffix (-ing, -ed, -er): adds k after a vowel + c
    /// (panic → panick) or doubles the final consonant where English requires it (run → runn).
    /// The caller appends the suffix.
    /// </summary>
    private static string StemForVowelSuffix(string word) {
      string lower = word.ToLowerInvariant();
      if (lower.Length >= 2 && lower[lower.Length - 1] == 'c' && IsVowel(lower[lower.Length - 2]))
        return word + Sfx(word, "k");
      if (ShouldDouble(lower))
        return word + word[word.Length - 1];
      return word;
    }

    /// <summary>
    /// Shared -s / -es / -ies / -ves logic for noun plurals (isNoun = true) and
    /// 3rd-person-singular verbs (isNoun = false). Expects a single word.
    /// </summary>
    private static string AddS(string word, bool isNoun) {
      string lower = word.ToLowerInvariant();
      char last = lower[lower.Length - 1];
      char prev = lower.Length > 1 ? lower[lower.Length - 2] : '\0';

      switch (last) {
        case 'y':
          if (ConsonantY(lower))
            return word.Substring(0, word.Length - 1) + Sfx(word, "ies");
          return word + Sfx(word, "s");

        case 's':
        case 'x':
          // boss → bosses, fox → foxes
          return word + Sfx(word, "es");

        case 'z':
          // quiz → quizzes, fez → fezzes; buzz → buzzes, topaz → topazes
          return word + ((IsVowel(prev) && CountSyllables(lower) == 1) ? Sfx(word, "zes") : Sfx(word, "es"));

        case 'h':
          // watch → watches, wish → wishes; stomach → stomachs, path → paths
          return word + (((prev == 'c' && !EndsWithAny(lower, k_sound_ch)) || prev == 's')
              ? Sfx(word, "es") : Sfx(word, "s"));

        case 'o':
          // Nouns default to -s (photo → photos); the -oes nouns live in the irregular table.
          // Verbs: go → goes, echo → echoes, but zoo → zoos.
          return word + ((!isNoun && !IsVowel(prev)) ? Sfx(word, "es") : Sfx(word, "s"));

        case 'f':
          if (isNoun && prev != 'f' && EndsWithAny(lower, ves_endings))
            return word.Substring(0, word.Length - 1) + Sfx(word, "ves");   // leaf → leaves
          return word + Sfx(word, "s");                                      // staff, roof → +s

        case 'e':
          if (isNoun && prev == 'f' && EndsWithAny(lower, ves_endings))
            return word.Substring(0, word.Length - 2) + Sfx(word, "ves");   // knife → knives
          return word + Sfx(word, "s");

        default:
          return word + Sfx(word, "s");
      }
    }
  }
}