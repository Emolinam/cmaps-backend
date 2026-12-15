namespace CMaps.Data.Excepcions;

// Un estat que ho impedeix: duplicat, lloc tancat... (409 a la part 2)
public class ConflicteException(string missatge) : CMapsException(missatge);