// Gera.Chess.PieceColor

using LinqToDB.Mapping;

public enum EndResult
{
    [MapValue("white")] 
    WhiteWon,

    [MapValue("black")]
    BlackWon
};