using LibraryAPICode.DTOs;
using LibraryAPICode.Models;
using LibraryAPICode.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPICode.Services;

public class AuthorService
{
    private readonly AuthorRepository _authorRepo;
    private readonly BookAuthorRepository _bookAuthorRepo;

    public AuthorService(AuthorRepository authorRepo, BookAuthorRepository bookAuthorRepo)
    {
        _authorRepo = authorRepo;
        _bookAuthorRepo = bookAuthorRepo;
    }

    public async Task<List<AuthorDto>> GetAllAuthorsAsync()
    {
        var authors = await _authorRepo.GetAllAuthorsAsync();

        return authors.Select(a => new AuthorDto
        {
            AuthorId = a.AuthorId,
            FullName = a.FullName,
            Biography = a.Biography,
            DateOfBirth = a.DateOfBirth,
            Nationality = a.Nationality
        }).ToList();
    }


    public async Task<AuthorDto> GetAuthorByIdAsync(Guid authorId)
    {
        var author = await _authorRepo.GetAuthorByIdAsync(authorId);
        if (author == null) return null;

        return new AuthorDto
        {
            AuthorId = author.AuthorId,
            FullName = author.FullName,
            Biography = author.Biography,
            DateOfBirth = author.DateOfBirth,
            Nationality = author.Nationality
        };
    }


    public async Task<AuthorDto> AddAuthorAsync(AuthorCreateDto dto)
    {
        var author = new Author
        {
            AuthorId = Guid.NewGuid(),
            FullName = dto.FullName,
            Biography = dto.Biography,
            DateOfBirth = dto.DateOfBirth,
            Nationality = dto.Nationality
        };

        await _authorRepo.AddAuthorAsync(author);

        return new AuthorDto
        {
            AuthorId = author.AuthorId,
            FullName = author.FullName,
            Biography = author.Biography,
            DateOfBirth = author.DateOfBirth,
            Nationality = author.Nationality
        };
    }


    public async Task UpdateAuthorAsync(Guid authorId, AuthorUpdateDto dto)
    {
        var author = await _authorRepo.GetAuthorByIdAsync(authorId);
        if (author == null)
            throw new Exception("Author not found");

        if (!string.IsNullOrWhiteSpace(dto.FullName))
            author.FullName = dto.FullName;

        if (!string.IsNullOrWhiteSpace(dto.Biography))
            author.Biography = dto.Biography;

        if (dto.DateOfBirth.HasValue)
            author.DateOfBirth = dto.DateOfBirth.Value;

        if (!string.IsNullOrWhiteSpace(dto.Nationality))
            author.Nationality = dto.Nationality;

        await _authorRepo.UpdateAuthorAsync(author);
    }


    public async Task DeleteAuthorAsync(Guid authorId)
    {
        await _authorRepo.DeleteAuthorAsync(authorId);
    }
}
