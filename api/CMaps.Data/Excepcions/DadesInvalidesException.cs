namespace CMaps.Data.Excepcions;

// Valors fora de rang que han passat la validació del DTO (400 a la part 2)
public class DadesInvalidesException(string missatge) : CMapsException(missatge);