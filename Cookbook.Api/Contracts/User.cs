namespace Cookbook.Api.Contracts;

public record AuthRequest(string Username, string Password);
public record AuthResponse(bool Authenticated);