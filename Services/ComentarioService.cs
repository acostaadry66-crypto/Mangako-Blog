using Mangako.Data;
using Mangako.Models;
using Microsoft.EntityFrameworkCore;

namespace Mangako.Services
{
    public class ComentarioService
    {
        private readonly MangakoDbContext _context;

        public ComentarioService(MangakoDbContext context)
        {
            _context = context;
        }

        // ===== CREATE =====
        public async Task<Comentario> CrearComentarioAsync(Comentario comentario)
        {
            comentario.FechaCreacion = DateTime.Now;

            _context.Comentarios.Add(comentario);
            await _context.SaveChangesAsync();

            return comentario;
        }

        // ===== READ =====
        public async Task<List<Comentario>> ObtenerTodosAsync()
        {
            return await _context.Comentarios
                .Include(c => c.Publicacion)
                .OrderByDescending(c => c.FechaCreacion)
                .ToListAsync();
        }

        public async Task<Comentario?> ObtenerPorIdAsync(int id)
        {
            return await _context.Comentarios
                .Include(c => c.Publicacion)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<Comentario>> ObtenerPorPublicacionAsync(int publicacionId)
        {
            return await _context.Comentarios
                .Where(c => c.PublicacionId == publicacionId)
                .OrderByDescending(c => c.FechaCreacion)
                .ToListAsync();
        }

        // ===== UPDATE =====
        public async Task<bool> ActualizarComentarioAsync(Comentario comentario)
        {
            try
            {
                _context.Comentarios.Update(comentario);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ===== DELETE =====
        public async Task<bool> EliminarComentarioAsync(int id)
        {
            try
            {
                var comentario = await _context.Comentarios.FindAsync(id);
                if (comentario == null) return false;

                _context.Comentarios.Remove(comentario);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ===== ESTADÍSTICAS =====
        public async Task<int> ContarTotalComentariosAsync()
        {
            return await _context.Comentarios.CountAsync();
        }
    }
}