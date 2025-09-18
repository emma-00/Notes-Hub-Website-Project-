using NoteHive.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace NoteHive.Data
{
    public class NoteContext : DbContext
    {
        public NoteContext(DbContextOptions<NoteContext> options)
            : base(options)
        {
        }

        public DbSet<Note> Notes { get; set; }
    }
}
