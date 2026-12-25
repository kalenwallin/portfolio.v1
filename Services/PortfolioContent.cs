using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Blazor.Services
{
    /// <summary>
    /// Loads the posts, events and timeline from Portfolio.v3, so this site
    /// always has the same content and categories without its own copy.
    /// </summary>
    public class PortfolioContent
    {
        private const string FeedUrl = "https://kalenwallin.com/api/portfolio";

        private readonly HttpClient http;
        private Task<PortfolioFeed> feed;

        public PortfolioContent(HttpClient http)
        {
            this.http = http;
        }

        /// <summary>Fetched once per visit. A failed request is retried by the next page.</summary>
        public Task<PortfolioFeed> GetAsync()
        {
            if (feed == null || feed.IsFaulted || feed.IsCanceled)
            {
                feed = http.GetFromJsonAsync<PortfolioFeed>(FeedUrl);
            }
            return feed;
        }
    }

    public class PortfolioFeed
    {
        public List<Category> Categories { get; set; } = new List<Category>();
        public About About { get; set; } = new About();

        public Category GetCategory(string id)
        {
            return Categories.Find(category => category.Id == id) ?? new Category();
        }
    }

    public class Category
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<Post> Posts { get; set; } = new List<Post>();
        public List<Event> Upcoming { get; set; } = new List<Event>();
        public List<Event> Past { get; set; } = new List<Event>();
    }

    public class Post
    {
        public string Url { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        /// <summary>YYYY-MM-DD, or null</summary>
        public string Published { get; set; }
        public string Cover { get; set; }

        public string Year => Published?.Split('-')[0];
    }

    public class Event
    {
        public string Date { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
        public string Details { get; set; }
    }

    public class About
    {
        public string Intro { get; set; }
        public List<TimelineYear> Timeline { get; set; } = new List<TimelineYear>();
    }

    public class TimelineYear
    {
        public string Year { get; set; }
        public List<TimelineEntry> Entries { get; set; } = new List<TimelineEntry>();
    }

    public class TimelineEntry
    {
        public string When { get; set; }
        public List<TextPart> Text { get; set; } = new List<TextPart>();
    }

    public class TextPart
    {
        public string Text { get; set; }
        public string Url { get; set; }
    }
}
