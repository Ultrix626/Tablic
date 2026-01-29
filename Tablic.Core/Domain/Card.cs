using System.Net.Http.Headers;

namespace Tablic.Core.Domain;

public sealed class Card
{
    public Suit Suit { get; }
    public Rank Rank { get; }

    public Card(Suit suit, Rank rank)
    {
        Suit = suit;
        Rank = rank;
    }

    /// <summary>
    /// Returns all possible values of this card in Tablic game
    /// </summary>
    public IEnumerable<int> GetPossibleValues()
    {
        return Rank switch
        {
            Rank.Ace => new[] { 1, 11 },
            Rank.Two => new[] { 2 },
            Rank.Three => new[] { 3 },
            Rank.Four => new[] { 4 },
            Rank.Five => new[] { 5 },
            Rank.Six => new[] { 6 },
            Rank.Seven => new[] { 7 },
            Rank.Eight => new[] { 8 },
            Rank.Nine => new[] { 9 },
            Rank.Ten => new[] { 10 },
            Rank.Jack => new[] { 12 },
            Rank.Queen => new[] { 13 },
            Rank.King => new[] { 14 },
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    public override string ToString()
    {
        return $"{Rank} of {Suit}";
    }
    // Gameplay branch test
}