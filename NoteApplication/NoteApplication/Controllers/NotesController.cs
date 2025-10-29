using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoteApplication.Data;
using NoteApplication.Models;
using NoteApplication.Models.Entities;
using System;
using System.Security.Cryptography.Xml;

namespace NoteApplication.Controllers
{
    /// <summary>
    /// 1.I have implemented global error handling exception by using middleware
 
    /// </summary>
    [ApiController]
    [Route("notes")]
    public class NotesController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public NotesController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

      
        [HttpPost("AddNote")]
        public IActionResult CreateNote([FromBody] AddNotesDto createDto)
        {
           
            var note = new Note
            {
                Title = createDto.Title,
                Content = createDto.Content,
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.Notes.Add(note);
            _dbContext.SaveChanges();

            return CreatedAtAction(nameof(GetNoteById), new { id = note.Id }, note);
        }

        [HttpGet("GetAllNotes")]
        public IActionResult GetAllNotes()
        {
            var query = _dbContext.Notes.AsQueryable();

          
            var list = query
                .OrderByDescending(n => n.CreatedAt)
                .ToList();

            return Ok(list);
        }

        
        [HttpGet("GetNoteById")]
        public IActionResult GetNoteById([FromQuery] int id)
        {
            var note = _dbContext.Notes.FirstOrDefault(n => n.Id == id);
            if (note == null)
                return NotFound(new { message = "Note not found." });

            return Ok(note);
        }

    
        [HttpDelete("DeleteNoteById")]
        public IActionResult DeleteNote([FromQuery] int id)
        {
            var note = _dbContext.Notes.FirstOrDefault(n => n.Id == id);
            if (note == null)
                return NotFound(new { message = "Note not found." });

            _dbContext.Notes.Remove(note);
            _dbContext.SaveChanges();

            return Ok(new { message = "Note deleted successfully." });
        }


        [HttpPut("UpdateNoteById")]
        public IActionResult UpdateNote([FromQuery] int id, [FromBody] UpdateNoteDto updateDto)
        {
            var existing = _dbContext.Notes.FirstOrDefault(n => n.Id == id);
            if (existing == null)
                return NotFound(new { message = "Note not found." });

            existing.Title = updateDto.Title;
            existing.Content = updateDto.Content;
       

            _dbContext.SaveChanges();

            return Ok(existing);
        }



        
        [HttpGet("GetNotesByFilteredKeywords")]
        public IActionResult GetNotesByFilteredKeywords([FromQuery] string? keyword)
        {
            var notes = _dbContext.Notes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string lowerKeyword = keyword.ToLower();

                notes = notes.Where(n =>
                    n.Title.ToLower().Contains(lowerKeyword) ||
                    (n.Content != null && n.Content.ToLower().Contains(lowerKeyword))
                );
                return Ok(notes);
            }


            return BadRequest("Keyword should not be null or empty!");
        }


    }
}
