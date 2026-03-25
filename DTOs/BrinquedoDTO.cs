namespace BrinquedosAPI.DTOs;

public class BrinquedoDTO
{
    public string Nome { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Classificacao { get; set; } = string.Empty; 
    public string Tamanho { get; set; } = string.Empty; 
    public decimal Preco { get; set; }
}