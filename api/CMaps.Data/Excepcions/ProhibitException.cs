namespace CMaps.Data.Excepcions;

// L'usuari no té permís: ressenyar el seu propi lloc (403 a la part 2)
public class ProhibitException(string missatge) : CMapsException(missatge);