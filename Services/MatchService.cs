using Microsoft.EntityFrameworkCore;
using Solera_Premier_League.Data;
using Solera_Premier_League.DTOs;
using Solera_Premier_League.Models;
using System.Security.Claims;


namespace Solera_Premier_League.Services
{
    public class MatchService : IMatchService
    {
        private readonly SPLDbContext _context;

        public MatchService(SPLDbContext context)
        {
            _context = context;
        }
        public async Task<string> CreateMatchAsync(MatchDTO dto, ClaimsPrincipal user)
        {
            // Only 'Organization' role can create
            if (!user.IsInRole("Organization"))
                return "Unauthorized";

            // Check team existence
            var team1Exists = await _context.Teams.AnyAsync(t => t.Id == dto.Team1Id);
            var team2Exists = await _context.Teams.AnyAsync(t => t.Id == dto.Team2Id);

            if (!team1Exists || !team2Exists)
                return "One or both teams do not exist.";

            if (dto.Team1Id == dto.Team2Id)
                return "Team1 and Team2 must be different.";

            // Prevent two matches at the same time
            bool timeConflict = await _context.Matches.AnyAsync(m =>
                m.MatchDate.Date == dto.MatchDate.Date &&
                m.MatchTime == dto.MatchTime
            );

            if (timeConflict)
                return "Another match is already scheduled at this time.";

            var match = new Match
            {
                Team1Id = dto.Team1Id,
                Team2Id = dto.Team2Id,
                MatchDate = dto.MatchDate,
                MatchTime = dto.MatchTime,
                Location = dto.Location
            };

            _context.Matches.Add(match);
            await _context.SaveChangesAsync();

            return "Match Created Successfully";
        }
    }
}

        //public async Task<string> CreateMatchAsync(MatchDTO dto)
        //{
        //    if (dto.Team1Id == dto.Team2Id)
        //        return "A match cannot be scheduled between the same team.";

        //    bool conflict = await _context.Matches.AnyAsync(m => m.MatchDateTime == dto.MatchDateTime);
        //    if (conflict)
        //        return "A match already exists at the selected time.";

        //    var match = new Match
        //    {
        //        Team1Id = dto.Team1Id,
        //        Team2Id = dto.Team2Id,
        //        MatchDateTime = dto.MatchDateTime,
        //        Location = dto.Location
        //    };

        //    _context.Matches.Add(match);
        //    await _context.SaveChangesAsync();
        //    return "Match scheduled successfully.";
        //}
    
