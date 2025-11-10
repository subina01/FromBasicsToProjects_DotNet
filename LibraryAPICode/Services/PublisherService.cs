using LibraryAPICode.DTOs;
using LibraryAPICode.Models;
using LibraryAPICode.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPICode.Services;

public class PublisherService
{
    private readonly PublisherRepository _publisherRepository;

    public PublisherService(PublisherRepository publisherRepository)
    {
        _publisherRepository = publisherRepository;
    }

    public async Task<List<PublisherDto>> GetAllPublishersAsync()
    {
        var publishers = await _publisherRepository.GetAllPublishersAsync();

        return publishers.Select(p => new PublisherDto
        {
            PublisherId = p.PublisherId,
            Name = p.Name,
            Address = p.Address,
            Website = p.Website,
            Email = p.Email,
        }).ToList();
    }

    public async Task<Publisher?> GetPublisherByIdAsync(Guid publisherId)
    {
        return await _publisherRepository.GetPublisherByIdAsync(publisherId);
    }

    public async Task<PublisherDto> AddPublisherAsync(PublisherCreateDto dto)
    {
        var publisher = new Publisher
        {
            PublisherId = Guid.NewGuid(),
            Name = dto.Name,
            Address = dto.Address,
            Website = dto.Website,
            Email = dto.Email
        };

        var createdPublisher = await _publisherRepository.AddPublisherAsync(publisher);

        return new PublisherDto
        {
            PublisherId = createdPublisher.PublisherId,
            Name = createdPublisher.Name,
            Address = createdPublisher.Address,
            Website = createdPublisher.Website,
            Email = createdPublisher.Email
        };
    }

    public async Task UpdatePublisherAsync(Guid publisherId, PublisherUpdateDto dto)
    {
        var publisher = await _publisherRepository.GetPublisherByIdAsync(publisherId);
        if (publisher == null)
            throw new Exception("Publisher not found");

        if (!string.IsNullOrWhiteSpace(dto.Name))
            publisher.Name = dto.Name;

        if (!string.IsNullOrWhiteSpace(dto.Address))
            publisher.Address = dto.Address;

        if (!string.IsNullOrWhiteSpace(dto.Website))
            publisher.Website = dto.Website;

        if (!string.IsNullOrWhiteSpace(dto.Email))
            publisher.Email = dto.Email;

        await _publisherRepository.UpdatePublisherAsync(publisher);
    }

    public async Task DeletePublisherAsync(Guid publisherId)
    {
        await _publisherRepository.DeletePublisherAsync(publisherId);
    }
}

