namespace CMaps.Data.Excepcions;

// Classe base de totes les excepcions pròpies: la consola les pot capturar totes juntes
public abstract class CMapsException(string missatge) : Exception(missatge);