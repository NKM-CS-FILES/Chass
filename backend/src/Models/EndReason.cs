// Gera.Chess.EndgameType

using LinqToDB.Mapping;

public enum EndReason {
    [MapValue("checkmate")]
    Checkmate,
    
    [MapValue("resigned")]
    Resigned,
    
    [MapValue("timeout")]
    Timeout,
    
    [MapValue("stalemate")]
    Stalemate,
    
    [MapValue("draw")]
    DrawDeclared,
    
    [MapValue("insufficient")]
    InsufficientMaterial,
    
    [MapValue("fifty")]
    FiftyMoveRule,
    
    [MapValue("repetition")]
    Repetition,
};