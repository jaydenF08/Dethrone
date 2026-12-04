namespace LeDuel
{
    /// <summary>Les trois actions du duel (version « roche-papier-ciseaux »).</summary>
    public enum Choice { Attaque = 0, Parade = 1, Feinte = 2 }

    /// <summary>Résultat d'une manche, du point de vue du joueur.</summary>
    public enum Outcome { Victoire, Defaite, Egalite }

    /// <summary>
    /// Règles du duel :
    ///   • la Parade bat l'Attaque  (elle la bloque)
    ///   • la Feinte bat la Parade  (elle la déjoue)
    ///   • l'Attaque bat la Feinte  (elle la prend de vitesse)
    /// </summary>
    public static class DuelRules
    {
        public static readonly Choice[] All = { Choice.Attaque, Choice.Parade, Choice.Feinte };

        public static bool Beats(Choice a, Choice b)
        {
            return (a == Choice.Parade && b == Choice.Attaque)
                || (a == Choice.Feinte && b == Choice.Parade)
                || (a == Choice.Attaque && b == Choice.Feinte);
        }

        public static Outcome Resolve(Choice player, Choice cpu)
        {
            if (player == cpu) return Outcome.Egalite;
            return Beats(player, cpu) ? Outcome.Victoire : Outcome.Defaite;
        }

        /// <summary>Identifiant utilisé dans les messages avec le téléphone et les noms d'images.</summary>
        public static string Id(Choice c)
        {
            switch (c)
            {
                case Choice.Parade: return "parade";
                case Choice.Feinte: return "feinte";
                default: return "attaque";
            }
        }

        public static string Id(Outcome o)
        {
            switch (o)
            {
                case Outcome.Victoire: return "victoire";
                case Outcome.Defaite: return "defaite";
                default: return "egalite";
            }
        }

        public static bool TryParse(string s, out Choice c)
        {
            c = Choice.Attaque;
            if (string.IsNullOrEmpty(s)) return false;
            switch (s.Trim().ToLowerInvariant())
            {
                case "attaque": c = Choice.Attaque; return true;
                case "parade": c = Choice.Parade; return true;
                case "feinte": c = Choice.Feinte; return true;
            }
            return false;
        }

        public static string Label(Choice c)
        {
            switch (c)
            {
                case Choice.Parade: return "Parade";
                case Choice.Feinte: return "Feinte";
                default: return "Attaque";
            }
        }

        /// <summary>« l'Attaque », « la Parade », « la Feinte ».</summary>
        private static string WithArticle(Choice c)
        {
            return c == Choice.Attaque ? "l'Attaque" : "la " + Label(c);
        }

        private static string Verb(Choice winner)
        {
            switch (winner)
            {
                case Choice.Parade: return "bloque";
                case Choice.Feinte: return "déjoue";
                default: return "prend de vitesse";
            }
        }

        /// <summary>Petite phrase qui explique le résultat de la manche.</summary>
        public static string Explain(Choice player, Choice cpu)
        {
            switch (Resolve(player, cpu))
            {
                case Outcome.Victoire:
                    return "Votre " + Label(player) + " " + Verb(player) + " " + WithArticle(cpu) + " de l'ordinateur.";
                case Outcome.Defaite:
                    string w = WithArticle(cpu);
                    return char.ToUpperInvariant(w[0]) + w.Substring(1) + " de l'ordinateur " + Verb(cpu) + " votre " + Label(player) + ".";
                default:
                    return "Vous avez tous les deux choisi : " + Label(player) + ".";
            }
        }
    }
}
