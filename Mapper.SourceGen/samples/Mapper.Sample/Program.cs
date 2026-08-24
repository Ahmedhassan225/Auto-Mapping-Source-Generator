using Mapper.Sample;

var user = new User
{
    Id = 1,
    Name = "Ahmed Hassan",
    Email = "ahmed@example.com"
};

UserDto dto = ObjectMapper.Map(user);
Console.WriteLine($"Mapped to DTO: {dto.Id} | {dto.Name} | {dto.Email}");

User roundTripped = ObjectMapper.Map(dto);
Console.WriteLine($"Mapped back:   {roundTripped.Id} | {roundTripped.Name} | {roundTripped.Email}");
