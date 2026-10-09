namespace FrankfurterProxyApi.Models.Dtos;

public record LoginDto(string Username, string Password);
public record AuthResponseDto(string Token, DateTime Expiration);