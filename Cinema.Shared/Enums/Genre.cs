namespace Cinema.Shared.Enums
{
    [Flags]
    public enum Genre
    {
        None = 0,

        Action = 1 << 0,
        Adventure = 1 << 1,
        Comedy = 1 << 2,
        Drama = 1 << 3,
        Romance = 1 << 4,
        Horror = 1 << 5,
        Thriller = 1 << 6,
        Crime = 1 << 7,

        SciFi = 1 << 8,
        Fantasy = 1 << 9,
        Superhero = 1 << 10,
        Supernatural = 1 << 11,

        Animation = 1 << 12,
        Family = 1 << 13,
        Musical = 1 << 14,

        Documentary = 1 << 15,
        Biography = 1 << 16,
        History = 1 << 17,
        War = 1 << 18,
        Sport = 1 << 19,

        Mystery = 1 << 20,
        Western = 1 << 21,
        Noir = 1 << 22,
        Disaster = 1 << 23,
        Anime = 1 << 24,
        Short = 1 << 25,
        Epic = 1 << 26,
        Satire = 1 << 27,
        Suspense = 1 << 28,
        Psychological = 1 << 29,
        Heist = 1 << 30
    }
}