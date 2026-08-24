using Mapper.SourceGen.Abstractions;

namespace Mapper.Sample;

[Map]
public class UserDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
