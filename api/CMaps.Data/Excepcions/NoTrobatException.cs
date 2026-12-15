namespace CMaps.Data.Excepcions;

// Un id que no existeix (404 a la part 2)
public class NoTrobatException(string missatge) : CMapsException(missatge);