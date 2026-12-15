namespace CMaps.Data.Excepcions;

// Falta X-Usuari-Id o l'usuari no existeix (401 a la part 2)
public class NoIdentificatException(string missatge) : CMapsException(missatge);