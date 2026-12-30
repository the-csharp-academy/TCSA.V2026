using TCSA.V2026.Data.Models;

namespace TCSA.V2026.Data.Curriculum;

public static class ScalabilityCourse
{
    private const int CourseId = 12;

    public static readonly Course Instance = new()
    {
        Id = CourseId,
        Level = CourseLevel.Intermediate,
        Title = "Introduction to Scalability",
        Description = "Explore a working restaurant reservation API, estimate Friday night traffic and explore how your API responds in the Aspire dashboard.",
        ImgUrl = "icons8-combo-chart-100.png",
        Articles =
        [
            new Article
            {
                Id = 500500,
                CourseId = CourseId,
                CourseDisplayId = 1,
                Title = "Introduction",
                Slug = "introduction-to-scalability-introduction",
                Description = "Can your reservation API handle the Friday dinner rush?",
                Area = Area.Course,
                ExperiencePoints = 1,
                Blocks =
                [
                    new Block
                    {
                        Paragraphs =
                        [
                            new Paragraph { Body = "Welcome to <b>Introduction to Scalability</b>! We're glad you're here. If you've ever built an API and wondered how many people could use it at once, you're in the right place. We'll explore that question together by helping a restaurant get ready for its busiest night of the week." },
                            new Paragraph { Body = "Chapters 1–14 each end with a <b>job interview question</b> based on what you've just learned. We've hidden a sample answer so you can give it a go first." },
                            new Paragraph { Body = "Try giving yourself a few minutes without notes, search engines or AI. Imagine you're sitting across from an interviewer and talk through your thinking out loud. If you're missing information, say what you'd ask. Then reveal the sample answer and see how your approach compares." }
                        ]
                    },
                    new Block
                    {
                        Title = "What is system design?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "<b>System design</b> is the process of deciding how the parts of an application work together to meet the needs of its users. It covers questions like where to store data, how to keep two customers from booking the same table and what should happen if the email service goes down. We're starting with <b>scalability</b> because you can explore it with a single API. As more customers arrive, you can measure how long they wait and test whether adding more resources helps." },
                        ]
                    },
                    new Block
                    {
                        Title = "Real-life scenario",
                        Paragraphs =
                        [
                            new Paragraph { Body = "It's Friday morning. You've just tested your restaurant reservation API. You can find a table for four, book it and cancel the reservation. Every test passes." },
                            new Paragraph { Body = "Then the marketing team calls. At noon, they'll send <b style='color: var(--mud-palette-error)'>10,000 customers</b> a link to book dinner at half price. They have one question for you. <b>Can we handle it?</b>" }
                        ]
                    },
                    new Block
                    {
                        Title = "When will customers click?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Suppose everyone clicks once and each click sends one availability request. If those clicks are spread evenly over an hour, your API receives about <b style='color: var(--mud-palette-error)'>three requests per second</b>. If they all arrive in the first ten seconds, that's <b style='color: var(--mud-palette-error)'>1,000 requests per second on average</b>." },
                            new Paragraph { Body = "The guest list stayed the same. The work your API has to do each second changed dramatically. Even a successful test with one customer tells you very little about how long the last customer in that rush will wait." },
                            new Paragraph { Body = "Scalability describes how well a system can handle more work as you give it more resources. To find out whether adding resources helps, you'll need a way to measure what your system can handle today." }
                        ]
                    },
                    new Block
                    {
                        Title = "The API you'll work with",
                        Paragraphs =
                        [
                            new Paragraph { Body = "We'll give you a working <b>ASP.NET Core Web API</b> that uses <b>EF Core</b> and a local <b>SQL Server</b> database. We'll generate sample data for <b style='color: var(--mud-palette-error)'>100 restaurants</b> and <b style='color: var(--mud-palette-error)'>a million reservations</b> so we can search for a free table against a realistic booking history." },
                            new Paragraph { Body = "You'll send an availability request in <b>Scalar</b> and check its duration under <b>Traces</b> in the <b>Aspire dashboard</b>. Then you'll use the trace ID to find the matching SQL commands in <b>Structured logs</b> and see how long each one took." },
                            new Paragraph { Body = "You should already be comfortable building a basic <b>C# Web API</b> and querying a database with <b>EF Core</b>. We'll set up <b>Aspire</b> together. In the next course, we'll use <b>k6</b> to recreate the rush and watch the dashboard as traffic increases." }
                        ]
                    },
                    new Block
                    {
                        Title = "Your first estimate",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Imagine <b style='color: var(--mud-palette-error)'>600 customers</b> open the link in the first minute. Each searches three times to compare dinner slots. How many availability requests per second should you expect on average?" },
                            new Paragraph { Body = "You should get <b style='color: var(--mud-palette-error)'>30 requests per second</b> (600 × 3 ÷ 60). Would testing at a steady <b style='color: var(--mud-palette-error)'>30 requests per second</b> be enough if most customers clicked in the first five seconds? Keep that question in mind as we explore what it means to scale." }
                        ]
                    },
                    new Block
                    {
                        Title = "Job interview question",
                        CssClass = "course-interview-block",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Our reservation API handled <b style='color: var(--mud-palette-error)'>10,000 customers</b> last Friday without any problems. Marketing expects the same number for tomorrow's promotion. Before you tell them we're ready, what would you ask, and why?" },
                            new Paragraph { Body = "<details><summary style='cursor: pointer'><b>Reveal sample answer</b></summary><p>I'd ask when customers searched for tables online last Friday and how marketing plans to reach them tomorrow. Last week's visits might have been spread across the day. A single push notification at noon could bring most of those customers to the API within minutes.</p><p>I'd also ask how many searches each customer is likely to make. Someone comparing several dinner slots sends more requests than someone who picks the first available table. I'd use those estimates to recreate the busiest few minutes in a load test and check how long customers wait and how many requests fail.</p></details>" }
                        ]
                    }
                ]
            },
            new Article
            {
                Id = 500501,
                CourseId = CourseId,
                CourseDisplayId = 2,
                Title = "What is Scalability?",
                Slug = "introduction-to-scalability-what-is-scalability",
                Description = "Compare two versions of the reservation API and find out how much extra traffic a second server can handle.",
                Area = Area.Course,
                ExperiencePoints = 1,
                Blocks =
                [
                    new Block
                    {
                        Paragraphs =
                        [
                            new Paragraph { Body = "Remember that half-price dinner promotion? Marketing has an update. A second group of restaurants wants in, and the team now expects twice as many searches at noon." },
                            new Paragraph { Body = "A teammate suggests running a second copy of the reservation API on another server. It sounds reasonable. If one server can handle half the traffic, surely two can handle all of it. What would have to be true for that to work?" }
                        ]
                    },
                    new Block
                    {
                        Title = "What does it mean to scale?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "<b>Scalability</b> describes how well a system can handle a growing workload as you give it more resources while still meeting its service goals. For our API, the workload is the number of table searches customers send each second. The extra resource is a second server." },
                            new Paragraph { Body = "Let's give ourselves a goal. During the promotion, at least <b style='color: var(--mud-palette-error)'>99 out of every 100 searches</b> should return a correct result within <b style='color: var(--mud-palette-error)'>one second</b>. We picked that target for this exercise. A real team would choose one based on what its customers need." },
                            new Paragraph { Body = "Now we can talk about <b>capacity</b>. It's the most work our system can sustain while meeting that goal. If the API accepts every search but customers wait ten seconds for a table to appear, we've already exceeded our target." }
                        ]
                    },
                    new Block
                    {
                        Title = "Which version would you choose?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Imagine we have two versions of our <b>ASP.NET Core Web API</b>. We test each on one server using the same restaurant data and the same mix of searches. Then we repeat each test with two identical API servers sharing the same <b>SQL Server</b> database. We split the searches evenly between them." },
                            new Paragraph { Body = "Here are the highest search rates each version sustained while meeting our goal. These are example results. We'll learn how to collect our own with <b>k6</b> later in the series." },
                            new Paragraph { Body = "<b>Version A</b> handles <b style='color: var(--mud-palette-error)'>100 searches per second</b> on one server and <b style='color: var(--mud-palette-error)'>120</b> on two." },
                            new Paragraph { Body = "<b>Version B</b> handles <b style='color: var(--mud-palette-error)'>80 searches per second</b> on one server and <b style='color: var(--mud-palette-error)'>150</b> on two." },
                            new Paragraph { Body = "If you only had one server, which version would you pick? What if you had two servers and expected <b style='color: var(--mud-palette-error)'>140 searches per second</b> at noon? Take a moment to decide before reading on." }
                        ]
                    },
                    new Block
                    {
                        Title = "Performance and scalability",
                        Paragraphs =
                        [
                            new Paragraph { Body = "<b>Performance</b> tells us how well a system works under specific conditions. On one server, Version A wins on capacity. It can serve more searches each second while keeping our promise to customers." },
                            new Paragraph { Body = "<b>Scalability</b> comes into view when we change the resources and compare the results. Adding a server gave Version A another <b style='color: var(--mud-palette-error)'>20 searches per second</b>. Version B gained <b style='color: var(--mud-palette-error)'>70</b>. It scaled better in this test, and it's the only version that met our expected peak on two servers." },
                            new Paragraph { Body = "Would a third server give Version B another <b style='color: var(--mud-palette-error)'>70 searches per second</b>? We haven't tested that yet. To see why the gains might shrink, let's step into the restaurant." }
                        ]
                    },
                    new Block
                    {
                        Title = "Two waiters, one kitchen",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Imagine a waiter rushing between tables while the chef waits for orders. A second waiter can get more orders to the kitchen and help the restaurant serve more diners. Now picture the same kitchen with every burner in use and a stack of orders waiting. How much sooner would dinner arrive if you hired a third waiter?" },
                            new Paragraph { Body = "The kitchen has become the <b>bottleneck</b>, the part of the system that limits how much work gets finished. Our API servers also share a resource. Every availability search asks the same database which tables are free." },
                            new Paragraph { Body = "A busy database could explain Version A's small gain. The numbers alone can't tell us the cause. We'd want to follow searches in the <b>Aspire dashboard</b> and see whether database calls take longer as traffic increases." },
                            new Paragraph { Body = "In the next chapter, we'll put names to the two measurements we've been using all along. How long does one customer wait, and how many searches can we finish each second? That's <b>latency and throughput</b>." }
                        ]
                    },
                    new Block
                    {
                        Title = "Job interview question",
                        CssClass = "course-interview-block",
                        Paragraphs =
                        [
                            new Paragraph { Body = "A teammate made our availability query faster. With the same server and the same traffic, the average search now takes <b style='color: var(--mud-palette-error)'>100 milliseconds</b> instead of <b style='color: var(--mud-palette-error)'>200 milliseconds</b>. They say the API is now twice as scalable. Do you agree? How would you check?" },
                            new Paragraph { Body = "<details><summary style='cursor: pointer'><b>Reveal sample answer</b></summary><p>We've cut the average wait in half at the traffic level we tested. That's a performance improvement. We haven't measured how much extra traffic either version can handle when we add resources.</p><p>I'd test both versions with the same data and search mix. For each version, I'd increase traffic until I found the highest search rate that still met our response time and correctness goal. Then I'd repeat the test with a second API server and compare how much capacity each version gained.</p></details>" }
                        ]
                    }
                ]
            },
            new Article
            {
                Id = 500502,
                CourseId = CourseId,
                CourseDisplayId = 3,
                Title = "Latency and Throughput",
                Slug = "introduction-to-scalability-latency-and-throughput",
                Description = "Measure how long customers wait for a table search and how many searches the API finishes each second.",
                Area = Area.Course,
                ExperiencePoints = 1,
                Blocks =
                [
                    new Block
                    {
                        Paragraphs =
                        [
                            new Paragraph { Body = "It's noon. The promotion is live, and you're watching the reservation dashboard. The API just finished more searches in a minute than ever before. Then a customer sends you a message. <b>Why does it take so long to find a table?</b>" },
                            new Paragraph { Body = "Can the dashboard and the customer both be right? Let's follow one search first, then zoom out and look at the whole restaurant." }
                        ]
                    },
                    new Block
                    {
                        Title = "Latency — how long did I wait?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "You pick Friday at 7 pm for four people and tap Search. Your browser sends a request to the API. A quarter of a second later, it has received the full response. For this search, the <b>latency</b> measured by the client was <b style='color: var(--mud-palette-error)'>250 milliseconds (ms)</b>." },
                            new Paragraph { Body = "Where you start and stop the clock matters. Suppose the server trace in the <b>Aspire dashboard</b> shows that the API spent <b style='color: var(--mud-palette-error)'>180 ms</b> handling that request. Where did the other <b style='color: var(--mud-palette-error)'>70 ms</b> go?" },
                            new Paragraph { Body = "The browser's timer includes time spent sending the request and receiving the response. The server's timer covers only its part of the trip. Both measurements are useful. If you want to know when the customer actually saw the tables, you'd also need to measure how long the browser took to display them." }
                        ]
                    },
                    new Block
                    {
                        Title = "Throughput — how much work did we finish?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "<b>Throughput</b> is the amount of work a system completes per unit of time. For the promotion, let's count successful availability searches per second. We'll track failed searches separately so a flood of quick errors can't make our results look good." },
                            new Paragraph { Body = "Suppose the API completes <b style='color: var(--mud-palette-error)'>7,200 successful searches</b> in one minute. Divide by the number of seconds in that minute to get the average throughput." },
                            new Paragraph { Body = "<b style='color: var(--mud-palette-error)'>7,200 searches ÷ 60 seconds = 120 successful searches per second</b>" },
                            new Paragraph { Body = "You might see this written as <b style='color: var(--mud-palette-error)'>120 RPS</b>. RPS stands for requests per second. When you see it on a dashboard, check what the chart counts. Requests arriving at the API and successful responses going back to customers can tell very different stories." }
                        ]
                    },
                    new Block
                    {
                        Title = "How can we finish 120 searches in a second?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "If each search takes a quarter of a second, shouldn't we finish only four per second? We would if we waited for each search to finish before starting the next one." },
                            new Paragraph { Body = "Think of a waiter taking an order from one table while the kitchen prepares food for another. Several orders are in progress at once. In software, we call this <b>concurrency</b>. While one request waits for <b>SQL Server</b> to return available tables, <b>ASP.NET Core</b> can work on other requests." },
                            new Paragraph { Body = "Imagine <b style='color: var(--mud-palette-error)'>30 customers</b> searching at the same time. Each starts a new search as soon as the previous one finishes. If every search takes exactly <b style='color: var(--mud-palette-error)'>250 ms</b>, each customer can finish four searches per second. Together they finish <b style='color: var(--mud-palette-error)'>30 × 4 = 120 searches per second</b>." }
                        ]
                    },
                    new Block
                    {
                        Title = "Back to the Friday rush",
                        Paragraphs =
                        [
                            new Paragraph { Body = "For the next ten seconds, <b style='color: var(--mud-palette-error)'>150 searches per second</b> come in. The API keeps completing <b style='color: var(--mud-palette-error)'>120 per second</b>. Assume nobody cancels and no requests fail. How many more searches will be waiting or in progress by the end of those ten seconds?" },
                            new Paragraph { Body = "Every second, 30 more searches arrive than finish. After ten seconds, that's <b style='color: var(--mud-palette-error)'>300 extra unfinished searches</b>. As the queue grows, customers can wait longer even while the API keeps finishing work at a record pace. Our customer and the dashboard were both right." },
                            new Paragraph { Body = "How many customers had a long wait? An average can hide a handful of painfully slow searches. In the next chapter, we'll use <b>percentiles</b> to find out what the experience was like for those customers." }
                        ]
                    },
                    new Block
                    {
                        Title = "Job interview question",
                        CssClass = "course-interview-block",
                        Paragraphs =
                        [
                            new Paragraph { Body = "After a release, our API still completes <b style='color: var(--mud-palette-error)'>100 successful searches per second</b>, but average client latency has doubled from <b style='color: var(--mud-palette-error)'>200 ms</b> to <b style='color: var(--mud-palette-error)'>400 ms</b>. A teammate says performance hasn't changed because throughput is the same. How would you respond, and what would you check first?" },
                            new Paragraph { Body = "<details><summary style='cursor: pointer'><b>Reveal sample answer</b></summary><p>We're finishing the same number of successful searches each second, but customers are waiting twice as long on average. Searches can overlap, so those two measurements are consistent.</p><p>I'd first check whether we're comparing similar traffic before and after the release. Did more searches come in, or did customers run more complex searches? If the workload looks similar, I'd compare client timings with server traces for the same requests to see where the extra time is being spent.</p></details>" }
                        ]
                    }
                ]
            },
            new Article
            {
                Id = 500503,
                CourseId = CourseId,
                CourseDisplayId = 4,
                Title = "Understanding Percentiles",
                Slug = "introduction-to-scalability-understanding-percentiles",
                Description = "Use p50, p95 and p99 to spot slow searches hidden by a fast average.",
                Area = Area.Course,
                ExperiencePoints = 1,
                Blocks =
                [
                    new Block
                    {
                        Paragraphs =
                        [
                            new Paragraph { Body = "The customer who messaged you during the Friday rush says a search took more than three seconds. You check the dashboard. The average wait was just <b style='color: var(--mud-palette-error)'>200 ms</b>. Before you ask them to check their Wi-Fi, let's look at the searches behind that number." }
                        ]
                    },
                    new Block
                    {
                        Title = "What the average leaves out",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Imagine two restaurants each received <b style='color: var(--mud-palette-error)'>100 searches</b> at noon. At the first restaurant, every search took exactly <b style='color: var(--mud-palette-error)'>200 ms</b>. At the second restaurant, the wait depended on the search." },
                            new Paragraph { Body = "At the second restaurant, <b style='color: var(--mud-palette-error)'>90 searches</b> took <b style='color: var(--mud-palette-error)'>100 ms</b> each, <b style='color: var(--mud-palette-error)'>8 searches</b> took <b style='color: var(--mud-palette-error)'>500 ms</b> each and the last <b style='color: var(--mud-palette-error)'>2 searches</b> took <b style='color: var(--mud-palette-error)'>3,500 ms</b> each." },
                            new Paragraph { Body = "Add up the time spent on all 100 searches at the second restaurant and divide by 100. Try it yourself before reading on." },
                            new Paragraph { Body = "<b style='color: var(--mud-palette-error)'>[(90 × 100) + (8 × 500) + (2 × 3,500)] ÷ 100 = 200 ms</b>" },
                            new Paragraph { Body = "Both restaurants have the same average. At the second restaurant, most searches were twice as fast as at the first, yet two took three and a half seconds. If you were investigating that customer's complaint, which restaurant would you look at first?" }
                        ]
                    },
                    new Block
                    {
                        Title = "Line up the searches",
                        Paragraphs =
                        [
                            new Paragraph { Body = "A <b>percentile</b> tells you how far up an ordered set of measurements you need to go to cover a given percentage of them. For latency, we sort the searches from fastest to slowest and read the wait time at that position." },
                            new Paragraph { Body = "Picture the second restaurant's 100 searches as a line. Positions <b style='color: var(--mud-palette-error)'>1–90</b> took <b style='color: var(--mud-palette-error)'>100 ms</b>. Positions <b style='color: var(--mud-palette-error)'>91–98</b> took <b style='color: var(--mud-palette-error)'>500 ms</b>. Positions <b style='color: var(--mud-palette-error)'>99–100</b> took <b style='color: var(--mud-palette-error)'>3,500 ms</b>." },
                            new Paragraph { Body = "With exactly 100 searches, we can use a simple method called <b>nearest rank</b>. To find the 95th percentile, count to the 95th search in the line and read its time. Some tools estimate percentiles differently, so their results can vary slightly." }
                        ]
                    },
                    new Block
                    {
                        Title = "Reading p50, p95 and p99",
                        Paragraphs =
                        [
                            new Paragraph { Body = "<b>p50</b> is the median. The 50th search took <b style='color: var(--mud-palette-error)'>100 ms</b>. At least half the searches finished in that time or less." },
                            new Paragraph { Body = "<b>p95</b> is the 95th percentile. The 95th search took <b style='color: var(--mud-palette-error)'>500 ms</b>. At least 95% of searches finished in half a second or less. In our example, <b style='color: var(--mud-palette-error)'>98%</b> did, because several searches took exactly the same time." },
                            new Paragraph { Body = "<b>p99</b> is the 99th percentile. The 99th search took <b style='color: var(--mud-palette-error)'>3,500 ms</b>. Now we can see the long wait our customer described. The slow end of the distribution is often called <b>tail latency</b>." },
                            new Paragraph { Body = "Notice what we're counting. One customer might try five different dinner slots. That's five searches, so a percentage of searches doesn't necessarily tell us the percentage of customers who had a slow experience." }
                        ]
                    },
                    new Block
                    {
                        Title = "Did we meet our goal?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "In Chapter 2, we promised that at least <b style='color: var(--mud-palette-error)'>99 out of every 100 searches</b> would return a correct result within <b style='color: var(--mud-palette-error)'>one second</b>. Assume every search at the second restaurant returned the right answer. Did we keep our promise?" },
                            new Paragraph { Body = "Only <b style='color: var(--mud-palette-error)'>98 searches</b> finished within one second. We missed the goal, even though the average and p95 both looked comfortably fast. If we'd stopped at p95, we'd have missed the very searches we needed to investigate." },
                            new Paragraph { Body = "When we run our own tests, we'll check failures alongside latency. A fast error can make a timing chart look great while a customer is still trying to find a table." },
                            new Paragraph { Body = "In the next chapter, we'll decide what our restaurant reservation system needs to do, starting with a question that sounds simple. What makes a table available?" }
                        ]
                    },
                    new Block
                    {
                        Title = "Job interview question",
                        CssClass = "course-interview-block",
                        Paragraphs =
                        [
                            new Paragraph { Body = "After a release, our search API's p50 stays at <b style='color: var(--mud-palette-error)'>120 ms</b>, but p95 rises from <b style='color: var(--mud-palette-error)'>400 ms</b> to <b style='color: var(--mud-palette-error)'>1,200 ms</b>. A teammate says that 95% of searches now take longer than a second. Is that what the numbers tell us? How would you find the actual percentage?" },
                            new Paragraph { Body = "<details><summary style='cursor: pointer'><b>Reveal sample answer</b></summary><p>No. The 95th percentile is a time threshold. It tells us how long it took to cover about 95% of searches, starting with the fastest. The median stayed steady, but the slower end got worse. We can't read the exact percentage over one second from those two percentiles.</p><p>I'd take the same set of searches used for the chart, count how many took more than one second, divide by the total number of searches and multiply by 100. For example, if 80 out of 1,000 searches took longer than a second, that's <b style='color: var(--mud-palette-error)'>8%</b>.</p></details>" }
                        ]
                    }
                ]
            },
            new Article
            {
                Id = 500504,
                CourseId = CourseId,
                CourseDisplayId = 5,
                Title = "The Restaurant Reservation System",
                Slug = "introduction-to-scalability-the-restaurant-reservation-system",
                Description = "Decide which tables a party can book and explore the five endpoints in the starter API.",
                Area = Area.Course,
                ExperiencePoints = 1,
                Blocks =
                [
                    new Block
                    {
                        Paragraphs =
                        [
                            new Paragraph { Body = "Let's take a break from the dashboard and put ourselves in the customer's shoes. You're meeting three friends for dinner on Friday. You pick a restaurant, enter <b style='color: var(--mud-palette-error)'>4 guests</b> and choose <b style='color: var(--mud-palette-error)'>7 pm</b>. The app shows a table by the window. What had to be true for that table to appear?" },
                            new Paragraph { Body = "In this chapter, we'll agree on the rules our <b>ASP.NET Core Web API</b> will follow. By the end, you'll be able to look at a restaurant's bookings and predict exactly which tables the API should return." }
                        ]
                    },
                    new Block
                    {
                        Title = "What does available mean?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Suppose the window table is booked for <b style='color: var(--mud-palette-error)'>8 pm</b>. It's empty at 7 pm, so can we offer it to you? Before we write a query, we need to ask the restaurant how long guests can keep a table." },
                            new Paragraph { Body = "For our first version, the restaurant gives every party <b style='color: var(--mud-palette-error)'>90 minutes</b>. Your dinner would run from <b style='color: var(--mud-palette-error)'>7 pm to 8:30 pm</b>, so you'd still be there when the next party arrived. That rules out the window table." },
                            new Paragraph { Body = "We'll use the same dinner hours for every restaurant in our local exercise. Dinner runs from <b style='color: var(--mud-palette-error)'>5 pm to 10 pm</b> each day, and bookings start on the hour or half hour. The whole meal must fit inside opening hours. That makes <b style='color: var(--mud-palette-error)'>8:30 pm</b> the last possible start time." },
                            new Paragraph { Body = "One party gets one table. A table can seat fewer guests than its capacity, but we won't join tables. A party of four can use a six-seat table or a four-seat table. Two empty tables for two won't help." }
                        ]
                    },
                    new Block
                    {
                        Title = "When do two bookings overlap?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "The manager tells us a party can sit down as soon as the previous booking ends. A reservation from <b style='color: var(--mud-palette-error)'>5:30 pm to 7 pm</b> leaves the table free for a <b style='color: var(--mud-palette-error)'>7 pm</b> booking. The two parties share a boundary, but they never need the table at the same time." },
                            new Paragraph { Body = "Here's the rule you'll find in the API's availability query. An existing booking conflicts if it <b>starts before the requested meal ends</b> and <b>ends after the requested meal starts</b>. Both conditions must be true. Only confirmed bookings for the same table count." },
                            new Paragraph { Body = "Notice the words <b>before</b> and <b>after</b>. If we included equality, a booking that ends at 7 pm would incorrectly block the next party from sitting down at 7 pm." }
                        ]
                    },
                    new Block
                    {
                        Title = "Which tables would you return?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Try running the search yourself. It's Friday, the party has <b style='color: var(--mud-palette-error)'>4 guests</b>, and the requested meal runs from <b style='color: var(--mud-palette-error)'>7 pm to 8:30 pm</b>. These are the only tables and bookings at the restaurant that evening." },
                            new Paragraph { Body = "<b>Table A</b> seats two and is free all evening." },
                            new Paragraph { Body = "<b>Table B</b> seats four. A confirmed booking runs from <b style='color: var(--mud-palette-error)'>5:30 pm to 7 pm</b>." },
                            new Paragraph { Body = "<b>Table C</b> seats six. A confirmed booking runs from <b style='color: var(--mud-palette-error)'>8 pm to 9:30 pm</b>." },
                            new Paragraph { Body = "<b>Table D</b> seats four. The customer who booked it for <b style='color: var(--mud-palette-error)'>7 pm</b> cancelled this morning." },
                            new Paragraph { Body = "Before you read on, write down the table letters you'd expect in the response and one reason for each decision." },
                            new Paragraph { Body = "The API should return <b>B and D</b>. B's previous guests finish just in time, and D's cancelled reservation no longer blocks the table. A is too small. C fits everyone, but its next booking overlaps the last half hour of dinner." }
                        ]
                    },
                    new Block
                    {
                        Title = "What data do we need?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "We'll use four entities. Imagine you choose Table B and the restaurant confirms your booking." },
                            new Paragraph { Body = "<b>Restaurant</b> identifies the venue you chose. We'll store its name and opening and closing times." },
                            new Paragraph { Body = "<b>Table</b> belongs to a restaurant and has a label and a seating capacity. Two restaurants can both have a Table B, so we'll use a unique table ID when booking." },
                            new Paragraph { Body = "<b>Customer</b> identifies the person making the reservation. We'll use sample customers with names and email addresses. Your three friends won't need separate accounts." },
                            new Paragraph { Body = "<b>Reservation</b> connects a customer to a table. It records the party size, start and end times, and a status of <b>Confirmed</b> or <b>Cancelled</b>. Keeping cancelled reservations lets us look up what happened to a booking later." }
                        ]
                    },
                    new Block
                    {
                        Title = "From a search to a booking",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Our starter API already has five endpoints. In the next chapter, you'll use them in this order to test the entire booking flow." },
                            new Paragraph { Body = "<code class='inline-code'>GET /restaurants</code><br>List the restaurants so you can choose one." },
                            new Paragraph { Body = "<code class='inline-code'>GET /restaurants/{id}/availability</code><br>Supply the date, start time and party size as query parameters. Return every table that fits. A valid search with no matches returns an empty list." },
                            new Paragraph { Body = "<code class='inline-code'>POST /reservations</code><br>Send the customer ID, table ID, start date and time, and party size. The API calculates the end time and checks availability again. If the table is still free, return <b>201 Created</b> with the reservation ID. If someone else booked it, return <b>409 Conflict</b>." },
                            new Paragraph { Body = "<code class='inline-code'>GET /reservations/{id}</code><br>Retrieve the booking and check that the table, time, party size and status match what you requested." },
                            new Paragraph { Body = "<code class='inline-code'>DELETE /reservations/{id}</code><br>Cancel the reservation. Mark it as cancelled so its history survives. Repeat your original search and check that Table B appears again, assuming nobody else has booked it." }
                        ]
                    },
                    new Block
                    {
                        Title = "What will we measure?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "The booking rules tell us whether the API gives the right answer. These are <b>functional requirements</b>. Our target for the Friday rush is a <b>non-functional requirement</b>. At least <b style='color: var(--mud-palette-error)'>99 out of every 100 searches</b> should return a correct result within <b style='color: var(--mud-palette-error)'>one second</b> under the agreed load." },
                            new Paragraph { Body = "Suppose our search returns only Table B in <b style='color: var(--mud-palette-error)'>20 ms</b>. That's fast, but it missed Table D. We'll use examples like this one to check our results before we start trying to make the search faster." },
                            new Paragraph { Body = "In the next chapter, we'll meet <b>Aspire</b> and see how it will help us follow a search through the application." }
                        ]
                    },
                    new Block
                    {
                        Title = "Job interview question",
                        CssClass = "course-interview-block",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Two customers search for the same dinner slot. Both see Table B. One customer books it, and a minute later the other clicks Book. Is that a bug in the search? What should the API do when it receives the second booking request?" },
                            new Paragraph { Body = "<details><summary style='cursor: pointer'><b>Reveal sample answer</b></summary><p>Both searches could have been correct when they ran. A search shows what's available at that moment. It doesn't hold the table for the customer.</p><p>The API should check the table again when it receives the second request. The first booking now blocks that slot, so I'd return <b>409 Conflict</b> and let the customer search again. If the business wanted a table guaranteed for a few minutes after selection, we'd need a separate rule for temporary holds.</p></details>" }
                        ]
                    }
                ]
            },
            new Article
            {
                Id = 500505,
                CourseId = CourseId,
                CourseDisplayId = 6,
                Title = "Getting Started with the Reservation API",
                Slug = "introduction-to-scalability-getting-started-with-the-reservation-api",
                Description = "Run the starter API locally and use Scalar to search for a table, book it and cancel the reservation.",
                Area = Area.Course,
                ExperiencePoints = 1,
                Blocks =
                [
                    new Block
                    {
                        Paragraphs =
                        [
                            new Paragraph { Body = "In the last chapter, you worked out which tables were free for a party of four. Now let's see if the API agrees. You'll find a table, book it, try to book it again and finally give it back." },
                            new Paragraph { Body = "We've built the first version for you so we can spend our time exploring how the application behaves as traffic grows. Today we'll establish a baseline for correctness. Later, when we try to speed up a search, we'll know exactly which results to expect." }
                        ]
                    },
                    new Block
                    {
                        Title = "Get the starter project",
                        Paragraphs =
                        [
                            new Paragraph { Body = "<a href='https://github.com/TheCSharpAcademy/TCSA.SystemsDesign.Scalability.RestaurantAPI/archive/refs/tags/starter.zip'><b>Download the starter API (ZIP)</b></a> and extract it to a folder you can easily find. This link points to the <code class='inline-code'>starter</code> tag on <b>GitHub</b>. Everyone gets the same version, even as we add features in later chapters." },
                            new Paragraph { Body = "This starter runs on <b>Windows</b> with the <b>.NET 11 SDK</b> and <b>SQL Server Express LocalDB</b>. Open a terminal in the extracted folder containing the <code class='inline-code'>.slnx</code> solution file and run these commands one at a time." },
                            new Paragraph { IsCode = true, Body = "dotnet --list-sdks\nsqllocaldb info" },
                            new Paragraph { Body = "Look for an SDK version beginning with <b>11.</b> and a local instance named <b>MSSQLLocalDB</b>. If the LocalDB command is missing, open <b>Visual Studio Installer</b>, choose <b>Modify</b> and look for <b>SQL Server Express LocalDB</b> under <b>Individual components</b>. Reopen your terminal after installation." }
                        ]
                    },
                    new Block
                    {
                        Title = "Find the booking rules",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Open the solution in <b>Visual Studio</b> or your preferred editor. You'll see the API project and a separate test project. Start with these three files in the API project." },
                            new Paragraph { Body = "<b>Data/SampleData.cs</b> contains the two restaurants, their tables and the bookings from Chapter 5. Find the cancelled reservation for Table D." },
                            new Paragraph { Body = "<b>BookingRules.cs</b> contains the availability query. Look for the two comparisons that let one party sit down just as another booking ends." },
                            new Paragraph { Body = "<b>Controllers/ReservationsController.cs</b> calls that same query before saving a reservation. Keep an eye on what it returns when a table is taken. You'll trigger that response shortly." }
                        ]
                    },
                    new Block
                    {
                        Title = "Start the API",
                        Paragraphs =
                        [
                            new Paragraph { Body = "From the solution folder, run the following command. Leave this terminal open while you work through the exercise." },
                            new Paragraph { IsCode = true, Body = "dotnet run --project TCSA.SystemsDesign.Scalability.RestaurantAPI --launch-profile http" },
                            new Paragraph { Body = "On the first development launch, <b>Entity Framework Core</b> creates the local <b>TcsaRestaurantStarter</b> database and applies the initial migration. A migration records changes to the database. This one creates the tables and inserts our sample data. You'll see the SQL statements in the terminal." },
                            new Paragraph { Body = "When you see <code class='inline-code'>Now listening on: http://localhost:5044</code>, open <a href='http://localhost:5044/scalar' target='_blank' rel='noopener'><b>Scalar</b></a>. It gives you a page where you can send requests and inspect responses. Keep this API local while you experiment. It doesn't require anyone to sign in." }
                        ]
                    },
                    new Block
                    {
                        Title = "Find a table for four",
                        Paragraphs =
                        [
                            new Paragraph { Body = "In <b>Scalar</b>, select <code class='inline-code'>GET /restaurants</code> and send a request. Find <b>The Window Seat</b>. Its restaurant ID is <b>1</b>." },
                            new Paragraph { Body = "Choose <code class='inline-code'>GET /restaurants/{id}/availability</code>. Enter <b>1</b> for id, <b>2030-01-04</b> for date, <b>19:00</b> for startTime and <b>4</b> for partySize. Send the request or <a href='http://localhost:5044/restaurants/1/availability?date=2030-01-04&amp;startTime=19:00&amp;partySize=4' target='_blank' rel='noopener'>open the same search in your browser</a>." },
                            new Paragraph { Body = "On a fresh database, you should see <b>Table B</b> (ID 2) and <b>Table D</b> (ID 4). Remember why Table C is missing? It seats six, but its next booking starts at <b style='color: var(--mud-palette-error)'>8 pm</b>, before our meal would end." }
                        ]
                    },
                    new Block
                    {
                        Title = "Book Table B",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Select <code class='inline-code'>POST /reservations</code> and replace the example request body with the JSON below. Use the time exactly as shown. The starter expects the restaurant's local time without a trailing Z or time zone offset." },
                            new Paragraph { IsCode = true, Body = "{\n  \"customerId\": 3,\n  \"tableId\": 2,\n  \"partySize\": 4,\n  \"startsAt\": \"2030-01-04T19:00:00\"\n}" },
                            new Paragraph { Body = "Send the request. Look for <b>201 Created</b> and copy the <code class='inline-code'>id</code> from the response. That's your reservation ID. The <code class='inline-code'>tableId</code> identifies the table itself." },
                            new Paragraph { Body = "Use your reservation ID in <code class='inline-code'>GET /reservations/{id}</code>. Check that the status is <b>Confirmed</b> and the meal ends at <b style='color: var(--mud-palette-error)'>8:30 pm</b>. Run the original availability search again. Only <b>Table D</b> should remain." },
                            new Paragraph { Body = "Now change just the customerId in the original POST body to <b>2</b> and send it again. You should get <b>409 Conflict</b>. That's the API protecting the first customer's booking." }
                        ]
                    },
                    new Block
                    {
                        Title = "Put the table back",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Send <code class='inline-code'>DELETE /reservations/{id}</code> with the reservation ID you saved. A successful cancellation returns <b>204 No Content</b>, so expect an empty response body." },
                            new Paragraph { Body = "Look up the same reservation again. Its status should now be <b>Cancelled</b>. Repeat the original search one last time and check that <b>B and D</b> are both available. Restarting the API preserves your bookings, so this step makes the exercise easy to repeat." }
                        ]
                    },
                    new Block
                    {
                        Title = "Run the integration tests",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Open a second terminal in the solution folder and run the test suite." },
                            new Paragraph { IsCode = true, Body = "dotnet test" },
                            new Paragraph { Body = "The starter includes <b style='color: var(--mud-palette-error)'>13 integration tests</b>. They send HTTP requests to a test copy of the API using a separate, temporary <b>LocalDB</b> database. The tests clean up their own database and leave your practice bookings alone." },
                            new Paragraph { Body = "Open <b>RestaurantApi.Tests/ReservationTests.cs</b> and find <code class='inline-code'>ChapterFive_SearchBookConflictAndCancel</code>. You've just walked through that test by hand. In the next chapter, we'll meet <b>Aspire</b> and explore how to see what happens inside the API during a request." }
                        ]
                    },
                    new Block
                    {
                        Title = "Job interview question",
                        CssClass = "course-interview-block",
                        Paragraphs =
                        [
                            new Paragraph { Body = "A teammate runs the same availability test twice. It passes the first time, but the second run fails because Table B is missing. Restarting the API doesn't help. What would you investigate first, and how would you make the test repeatable?" },
                            new Paragraph { Body = "<details><summary style='cursor: pointer'><b>Reveal sample answer</b></summary><p>I'd check whether the first run created a confirmed booking for Table B and left it in the database. Restarting the API doesn't undo a saved reservation. I'd look up the reservation by ID and check its status and time slot.</p><p>For an automated test, I'd start with known data in an isolated test database. I'd reset the data between tests that change the same bookings, or give each test its own fixture. That way a failure halfway through one test can't change what the next test finds.</p></details>" }
                        ]
                    }
                ]
            },
            new Article
            {
                Id = 500506,
                CourseId = CourseId,
                CourseDisplayId = 7,
                Title = "Introduction to Aspire",
                Slug = "introduction-to-scalability-introduction-to-aspire",
                Description = "Follow a slow availability search and learn how Aspire brings logs, metrics and traces together.",
                Area = Area.Course,
                ExperiencePoints = 1,
                Blocks =
                [
                    new Block
                    {
                        Paragraphs =
                        [
                            new Paragraph { Body = "Remember the search for a table for four on Friday evening? You sent a request in <b>Scalar</b> and got back Tables B and D. Now imagine running that same search twice. The first response comes back in <b style='color: var(--mud-palette-error)'>150 ms</b>. The second takes <b style='color: var(--mud-palette-error)'>2 seconds</b>. Both return the right tables." },
                            new Paragraph { Body = "Where did the extra time go? You could start by reading the SQL commands in the terminal. But imagine trying to pick out the ones that belong to your search while a hundred other customers are looking for tables. This is where <b>Aspire</b> can help." }
                        ]
                    },
                    new Block
                    {
                        Title = "What is Aspire?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "<b>Aspire</b> is a toolkit for describing the parts of an application, running them together and observing how they behave. In our case, we'll use it to start the reservation API and inspect what happens when someone searches for a table." },
                            new Paragraph { Body = "You might have heard about Aspire in the context of microservices. We can use it with the single <b>ASP.NET Core Web API</b> you already have. We'll keep the same controllers, booking rules and <b>SQL Server LocalDB</b> database." }
                        ]
                    },
                    new Block
                    {
                        Title = "Three names to remember",
                        Paragraphs =
                        [
                            new Paragraph { Body = "<b>AppHost</b> is the project we'll start when we want to run the application. It describes the resources Aspire should manage. Our first resource will be the reservation API. Later, if we add a background worker to send booking reminders, we can describe it here too. Coordinating how these pieces start and work together is called <b>orchestration</b>." },
                            new Paragraph { Body = "<b>ServiceDefaults</b> is a small project containing shared setup code. Our API will reference it and call <code class='inline-code'>AddServiceDefaults()</code> during startup. That call configures <b>OpenTelemetry</b>, which helps the API collect and send information about what it's doing. We call that information <b>telemetry</b>." },
                            new Paragraph { Body = "The <b>Aspire dashboard</b> is where we'll see the running API and explore the telemetry it sends. You'll still use <b>Scalar</b> to send a request. Then you'll switch to the dashboard to investigate it." },
                            new Paragraph { Body = "Here's a useful distinction for our starter. The API will keep connecting to LocalDB directly. Since we won't register LocalDB as an AppHost resource, you shouldn't expect to see a separate database row in the dashboard." }
                        ]
                    },
                    new Block
                    {
                        Title = "Logs, metrics and traces",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Imagine the restaurant manager calls to say the booking page feels slow. You have three ways to investigate, each useful for a different question." },
                            new Paragraph { Body = "<b>Metrics — how widespread is the slowdown?</b> Metrics summarize measurements across many requests. A chart of request durations can help you spot when the slowdown began. Think back to Chapter 4. Did the typical search slow down, or did the longest waits get worse?" },
                            new Paragraph { Body = "<b>Traces — where did one request spend its time?</b> A trace follows a single operation. Each timed step is called a <b>span</b>. You might see a span for the incoming HTTP request and, inside it, a shorter span for a database call. The API needs database instrumentation to capture that second span." },
                            new Paragraph { Body = "<b>Logs — what happened along the way?</b> Logs record individual events, such as a database command failing. When a log entry carries the same trace ID as your slow request, you can connect the two even if hundreds of other requests ran at the same time." }
                        ]
                    },
                    new Block
                    {
                        Title = "Read your first trace",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Let's practise with an example before we install anything. Imagine the dashboard shows a search with two spans. The database call starts and finishes while the API is handling the request." },
                            new Paragraph { Body = "<b>Availability request</b> — <b style='color: var(--mud-palette-error)'>800 ms</b> from start to finish.<br><b>Database call</b> — <b style='color: var(--mud-palette-error)'>600 ms</b> inside that request." },
                            new Paragraph { Body = "How long did the API spend handling the request? Would you add those numbers together?" },
                            new Paragraph { Body = "The request took <b style='color: var(--mud-palette-error)'>800 ms</b>. The database call is already included in that time. Adding the spans would count those <b style='color: var(--mud-palette-error)'>600 ms</b> twice. That leaves <b style='color: var(--mud-palette-error)'>200 ms</b> outside the database call." },
                            new Paragraph { Body = "The database call accounted for <b style='color: var(--mud-palette-error)'>75%</b> of this request. I'd compare it with the same call in a few fast searches before changing the query. One trace gives us a place to look. Comparing traces helps us decide whether we've found a pattern." }
                        ]
                    },
                    new Block
                    {
                        Title = "What comes next?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "In the next chapter, we'll add <b>AppHost</b> and <b>ServiceDefaults</b> to the solution you downloaded in Chapter 6. Keep that solution handy. Our first check will be familiar. Can we still find Tables B and D, and can we find the request that returned them in the dashboard?" },
                            new Paragraph { Body = "If you'd like to explore further, the Aspire documentation covers <a href='https://aspire.dev/hub/glossary/service-defaults/' target='_blank' rel='noopener'>service defaults</a> and the <a href='https://aspire.dev/dashboard/overview/' target='_blank' rel='noopener'>dashboard</a>." }
                        ]
                    },
                    new Block
                    {
                        Title = "Job interview question",
                        CssClass = "course-interview-block",
                        Paragraphs =
                        [
                            new Paragraph { Body = "A teammate can see the reservation API running in the Aspire dashboard and can search for tables in Scalar. The dashboard shows a trace for the HTTP request, but there's no separate span for the database call. Does that mean the API skipped the database? How would you check?" },
                            new Paragraph { Body = "<details><summary style='cursor: pointer'><b>Reveal sample answer</b></summary><p>I'd first check whether the API is configured to record database calls. An HTTP span tells us the API received the request. It doesn't guarantee that every operation inside it was recorded.</p><p>I'd run one search locally and look for the matching <b>EF Core</b> command in the logs. If I can see the query there, I'd check the database tracing configuration and repeat the search. I wouldn't conclude that the API skipped the database from the missing span alone.</p></details>" }
                        ]
                    }
                ]
            },
            new Article
            {
                Id = 500507,
                CourseId = CourseId,
                CourseDisplayId = 8,
                Title = "Adding Aspire to Our Application",
                Slug = "introduction-to-scalability-adding-aspire-to-our-application",
                Description = "Add Aspire to the reservation API in Visual Studio, start AppHost and find your first availability trace.",
                Area = Area.Course,
                ExperiencePoints = 1,
                Blocks =
                [
                    new Block
                    {
                        Paragraphs =
                        [
                            new Paragraph { Body = "Let's put <b>Aspire</b> to work. By the end of this chapter, you'll have two browser tabs open. In <b>Scalar</b>, you'll search for a table for four. In the <b>Aspire dashboard</b>, you'll find the trace for that exact request." },
                            new Paragraph { Body = "We'll use the working solution from Chapter 6. Keep your controllers, booking rules and <b>SQL Server LocalDB</b> database as they are. The only thing we're changing today is how we start the API and observe it." }
                        ]
                    },
                    new Block
                    {
                        Title = "Before you start",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Stop the API if it's still running. In <b>Visual Studio</b>, use <b>Stop Debugging</b>. If you started it in a terminal, press <code class='inline-code'>Ctrl+C</code> there. Otherwise, the old process might keep the port we need or receive the requests we're trying to trace." },
                            new Paragraph { Body = "Open the starter's <code class='inline-code'>.slnx</code> file in <b>Visual Studio</b>. In Solution Explorer, you should see the API project and <b>RestaurantApi.Tests</b>. If you haven't run the starter yet, complete the Chapter 6 exercise first so you know what a successful search looks like." }
                        ]
                    },
                    new Block
                    {
                        Title = "Add Aspire to the API project",
                        Paragraphs =
                        [
                            new Paragraph { Body = "In <b>Solution Explorer</b>, right-click <b>TCSA.SystemsDesign.Scalability.RestaurantAPI</b>, the project containing the Controllers folder. Choose <b>Add</b>, then <b>Aspire Orchestrator Support</b>. Some versions label it <b>.NET Aspire Orchestrator Support</b>." },
                            new Paragraph { Body = "Accept the suggested project names and confirm the changes. If you're asked to choose an AppHost language, choose <b>C#</b>. Let Visual Studio finish restoring packages before you continue." },
                            new Paragraph { Body = "If the menu item is missing, check that you clicked the API project itself. Then check your <b>ASP.NET and web development</b> installation in <b>Visual Studio Installer</b> and make sure your Visual Studio version supports the starter's <b>.NET 11 SDK</b>." },
                            new Paragraph { Body = "You should now see four projects. Look for the API, <b>RestaurantApi.Tests</b> and two new projects ending in <b>.AppHost</b> and <b>.ServiceDefaults</b>. If the tests disappeared from Solution Explorer, right-click the solution, choose <b>Add &gt; Existing Project</b> and select <code class='inline-code'>RestaurantApi.Tests/RestaurantApi.Tests.csproj</code>." }
                        ]
                    },
                    new Block
                    {
                        Title = "Who starts the API?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Open <code class='inline-code'>AppHost.cs</code> in the <b>AppHost</b> project. With <b>Aspire 17</b>, Visual Studio may show a line through <code class='inline-code'>AddProject</code>. That method is obsolete. Replace the existing API registration with the <code class='inline-code'>AddDotnetProject</code> call below. If your template already uses it, check the name and path. Register the API only once." },
                            new Paragraph { IsCode = true, Body = "var builder = DistributedApplication.CreateBuilder(args);\n\nbuilder.AddDotnetProject(\n    \"restaurant-api\",\n    \"../TCSA.SystemsDesign.Scalability.RestaurantAPI/TCSA.SystemsDesign.Scalability.RestaurantAPI.csproj\");\n\nbuilder.Build().Run();" },
                            new Paragraph { Body = "The first argument gives the API its dashboard name, <b>restaurant-api</b>. The second tells AppHost where to find the project file. The <code class='inline-code'>../</code> takes us up one folder from AppHost into the solution folder. The last line starts the application." },
                            new Paragraph { Body = "If Visual Studio can't find <code class='inline-code'>AddDotnetProject</code>, check the AppHost project's NuGet packages. It needs <b>Aspire.Hosting.Dotnet</b> at the same version as <b>Aspire.Hosting.AppHost</b>." },
                            new Paragraph { Body = "Notice what's missing. We haven't asked AppHost to start a database. Our API still connects to the same local database it used in Chapter 6, so your bookings survive the switch." }
                        ]
                    },
                    new Block
                    {
                        Title = "How does the API send telemetry?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Now open <code class='inline-code'>Program.cs</code> in the <b>API</b> project. Check for the two calls below. If Visual Studio already added them, leave them in place. If either is missing, add just that call at the location shown. The snippets show parts of your file, so keep the code between them." },
                            new Paragraph { IsCode = true, Body = "var builder = WebApplication.CreateBuilder(args);\n\nbuilder.AddServiceDefaults();" },
                            new Paragraph { Body = "The API calls <code class='inline-code'>AddServiceDefaults()</code> before building the app. Open <code class='inline-code'>Extensions.cs</code> in <b>ServiceDefaults</b> and look for <code class='inline-code'>ConfigureOpenTelemetry</code>. That's where the starter telemetry setup lives. When AppHost launches the API, it supplies the destination for that telemetry." },
                            new Paragraph { IsCode = true, Body = "var app = builder.Build();\n\napp.MapDefaultEndpoints();" },
                            new Paragraph { Body = "The second call exposes the default health endpoints in development. It gives us a way to check whether the application is responding. The telemetry setup happens in the first call." },
                            new Paragraph { Body = "If the compiler can't find either method, check the API's project references. The API needs a reference to <b>ServiceDefaults</b>. You can add it by right-clicking <b>Dependencies</b> under the API, choosing <b>Add Project Reference</b> and selecting the ServiceDefaults project." }
                        ]
                    },
                    new Block
                    {
                        Title = "Start the AppHost",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Right-click the <b>AppHost</b> project and choose <b>Set as Startup Project</b>. Press <code class='inline-code'>F5</code>. This time, you're asking AppHost to start the API for you." },
                            new Paragraph { Body = "The <b>Aspire dashboard</b> should open in your browser. If it doesn't, open the dashboard login link printed in the AppHost output. Keep that link private because it can include a sign-in token." },
                            new Paragraph { Body = "On the <b>Overview</b> page, select <b>restaurant-api</b> and wait for it to start. In the previous dashboard layout, use <b>Resources</b>. Open its HTTP or HTTPS endpoint in a new tab. The starter redirects the root address to <b>Scalar</b>. You can also append <code class='inline-code'>/scalar</code> to the endpoint." },
                            new Paragraph { Body = "Use the address shown on the resource row. If you reuse a bookmark from Chapter 6, you could end up sending the request to a different process." }
                        ]
                    },
                    new Block
                    {
                        Title = "Find your first trace",
                        Paragraphs =
                        [
                            new Paragraph { Body = "In <b>Scalar</b>, select <code class='inline-code'>GET /restaurants/{id}/availability</code>. Use the same values as last time and send the request once." },
                            new Paragraph { Body = "<b>id</b> = 1<br><b>date</b> = 2030-01-04<br><b>startTime</b> = <b style='color: var(--mud-palette-error)'>19:00</b><br><b>partySize</b> = <b style='color: var(--mud-palette-error)'>4</b>" },
                            new Paragraph { Body = "If you cancelled your practice booking in Chapter 6, you should get <b>Tables B and D</b>. If B is missing, check whether you still have a confirmed booking for that time." },
                            new Paragraph { Body = "Switch to the dashboard and open <b>Traces</b>. Look for the recent <b>GET</b> request whose path ends in <code class='inline-code'>/availability</code>. Opening Scalar can generate its own requests, so check the route before selecting a trace." },
                            new Paragraph { Body = "Open the trace and find the duration of the HTTP request. Send the same search again and compare the two durations. If the first request took longer, what might the application have needed to prepare the first time? Keep both measurements for the next chapter." },
                            new Paragraph { Body = "In the video, the two availability requests took <b style='color: var(--mud-palette-error)'>0.97 seconds</b> and <b style='color: var(--mud-palette-error)'>0.11 seconds</b>. Your timings may differ. Each trace measures the whole HTTP request, including the time spent running SQL commands." },
                            new Paragraph { Body = "Even if the trace shows just one HTTP span, you can still inspect the SQL that <b>EF Core</b> sent to the database. Let's find the query that decided which tables to show you." }
                        ]
                    },
                    new Block
                    {
                        Title = "Inspect the SQL behind your search",
                        Paragraphs =
                        [
                            new Paragraph { Body = "In <b>Traces</b>, find your availability request and note the short <b>trace ID</b> beside the route. In this starter, each search produces one HTTP trace with one span." },
                            new Paragraph { Body = "Now switch to <b>Structured logs</b> in the top navigation and select <b>restaurant-api</b>. Look for <code class='inline-code'>Executed DbCommand</code> rows with that same trace ID on the right. For a valid search, you'll see two matching SQL commands. Open the one containing <code class='inline-code'>FROM [Tables]</code>." },
                            new Paragraph { Body = "Expand the <b>Message</b> field to open the full query. Select <b>SQL</b> in the language dropdown if it isn't already selected. The syntax highlighting makes it easier to follow the booking rules." },
                            new Paragraph { Body = "Can you spot the two checks from Chapter 5? Find the capacity comparison in the <code class='inline-code'>WHERE</code> clause. Then look inside <code class='inline-code'>NOT EXISTS</code> for the start and end time comparisons. They exclude tables with a confirmed reservation that overlaps your meal." },
                            new Paragraph { Body = "The duration beside <code class='inline-code'>Executed DbCommand</code> measures that one database command. Compare it with the duration of the whole HTTP request. You're reading a log entry linked to the trace, which explains why you can see the SQL even without a separate database span." },
                            ArticleHelper.Video("/vid/scalability8.mp4")
                        ]
                    },
                    new Block
                    {
                        Title = "Job interview question",
                        CssClass = "course-interview-block",
                        Paragraphs =
                        [
                            new Paragraph { Body = "A developer starts the API directly from Visual Studio. The availability search returns <b>200 OK</b>, but no new trace appears in the Aspire dashboard they left open. What would you check before changing the code?" },
                            new Paragraph { Body = "<details><summary style='cursor: pointer'><b>Reveal sample answer</b></summary><p>I'd check which process handled the request. Starting the API directly can leave it without the telemetry destination that AppHost normally supplies. A successful response tells me the API works, but it doesn't tell me where the trace went.</p><p>I'd stop the standalone API, start AppHost and open the API endpoint from the dashboard’s <b>Overview</b> page (<b>Resources</b> in the previous layout). Then I'd repeat the search and check the dashboard's time and resource filters. If the trace was still missing, I'd check that the API calls <code class='inline-code'>AddServiceDefaults()</code> and that the telemetry exporter is configured.</p></details>" }
                        ]
                    }
                ]
            },
            new Article
            {
                Id = 500508,
                CourseId = CourseId,
                CourseDisplayId = 9,
                Title = "Exploring the Aspire Dashboard",
                Slug = "introduction-to-scalability-exploring-the-aspire-dashboard",
                Description = "Compare two availability traces, inspect SQL commands and discover how fast errors can hide a problem.",
                Area = Area.Course,
                ExperiencePoints = 1,
                Blocks =
                [
                    new Block
                    {
                        Paragraphs =
                        [
                            new Paragraph { Body = "In the Chapter 8 video, two availability requests took <b style='color: var(--mud-palette-error)'>0.97 seconds</b> and <b style='color: var(--mud-palette-error)'>0.11 seconds</b>. That's a difference of <b style='color: var(--mud-palette-error)'>860 ms</b>. If someone asked you whether the database caused the delay, what would you show them?" },
                            new Paragraph { Body = "Let's use the <b>Aspire dashboard</b> to investigate. Then we'll change one detail in a search and see if you can tell which part of the API ran just by looking at the evidence it left behind." }
                        ]
                    },
                    new Block
                    {
                        Title = "Overview — find the running API",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Start <b>AppHost</b> and select <b>restaurant-api</b> on the <b>Overview</b> page. If you're using the previous dashboard layout, start on <b>Resources</b>. Open the API endpoint in a second tab so you can switch between <b>Scalar</b> and the dashboard." },
                            new Paragraph { Body = "The API can be running even when a customer can't find a table. The status tells us about the process. To find out what happened to a particular search, we'll need a request we can follow." },
                            new Paragraph { Body = "In <b>Scalar</b>, open <code class='inline-code'>GET /restaurants/{id}/availability</code>. Use restaurant ID <b>1</b>, date <b>2030-01-04</b>, startTime <b>19:00</b> and partySize <b>4</b>. Send the request twice. Keep the search open for a moment. We'll come back to it." }
                        ]
                    },
                    new Block
                    {
                        Title = "Traces — compare two searches",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Open <b>Traces</b>, select <b>restaurant-api</b> and type <code class='inline-code'>availability</code> in the filter. Use the timestamps to find the two requests you just sent. Each has its own <b>trace ID</b>, even though the route and search details are identical." },
                            new Paragraph { Body = "Open the slower trace. Write down its trace ID and duration, then do the same for the faster one. Watch the units. A duration of <b style='color: var(--mud-palette-error)'>0.11 seconds</b> is <b style='color: var(--mud-palette-error)'>110 ms</b>." },
                            new Paragraph { Body = "If the first search was slower, you might suspect that <b>EF Core</b> was preparing the query for the first time. That's a useful hypothesis. Before we settle on it, let's see how much time the recorded database commands can explain." }
                        ]
                    },
                    new Block
                    {
                        Title = "Console logs and structured logs",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Open <b>Console logs</b>. This is the output you'd normally see in the terminal. Scroll back to startup and look for <code class='inline-code'>Now listening on</code>. It's a handy place to check which address the API opened or why it failed to start." },
                            new Paragraph { Body = "Now open <b>Structured logs</b>. Expand a recent <code class='inline-code'>Executed DbCommand</code> entry. Alongside the message, look for fields such as the command text and elapsed time. These fields let you examine a specific event without picking through a screen full of SQL." },
                            new Paragraph { Body = "Stay in <b>Structured logs</b> and select <b>restaurant-api</b>. Look for the two <code class='inline-code'>Executed DbCommand</code> rows whose trace ID on the right matches the ID you noted for the slower search." },
                            new Paragraph { Body = "Open the two matching entries. One looks up the restaurant in <code class='inline-code'>[Restaurants]</code>. The other searches <code class='inline-code'>[Tables]</code> for availability. Record both command durations, then repeat with the faster search's trace ID." },
                            new Paragraph { Body = "Suppose the commands in the slower request took <b style='color: var(--mud-palette-error)'>2 ms</b> and <b style='color: var(--mud-palette-error)'>5 ms</b>. Together they account for <b style='color: var(--mud-palette-error)'>7 ms</b> of a <b style='color: var(--mud-palette-error)'>970 ms</b> request. Where did the other <b style='color: var(--mud-palette-error)'>963 ms</b> go? These command timings alone can't tell us. They leave out work such as preparing the query and turning the results into a response. We'd need more measurements to locate the delay." }
                        ]
                    },
                    new Block
                    {
                        Title = "Try it — make one query disappear",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Back in <b>Scalar</b>, change only <code class='inline-code'>startTime</code> from <b style='color: var(--mud-palette-error)'>19:00</b> to <b style='color: var(--mud-palette-error)'>19:15</b>. Before sending the request, predict which SQL commands you'll see. Will the API look up the restaurant? Will it search for tables?" },
                            new Paragraph { Body = "Send the request. You should receive <b>400 Bad Request</b> because bookings must start on the hour or half hour. In <b>Traces</b>, find the new availability request and note its trace ID. You'll still see one HTTP span, just as you did for the valid search." },
                            new Paragraph { Body = "Switch to <b>Structured logs</b>. Count the <code class='inline-code'>Executed DbCommand</code> rows with this new trace ID. This time you should find just <b>one database command</b>." },
                            new Paragraph { Body = "You should find the restaurant lookup, but no query against <code class='inline-code'>[Tables]</code>. Open <b>RestaurantsController.cs</b> and follow the <code class='inline-code'>Availability</code> method. It loads the restaurant to get its opening hours, checks the requested time and returns early. The call to <code class='inline-code'>AvailableTables</code> never runs." },
                            new Paragraph { Body = "Change the time back to <b style='color: var(--mud-palette-error)'>19:00</b> and send another request. Check that the table query returns. You've just used the dashboard to follow two paths through the same endpoint without setting a breakpoint." }
                        ]
                    },
                    new Block
                    {
                        Title = "Metrics — look beyond one request",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Select <b>Metrics</b> and choose <b>restaurant-api</b>. Look for <code class='inline-code'>http.server.request.duration</code>. This metric records how long the server spends handling HTTP requests. It's a <b>histogram</b>, which groups timings into ranges so you can see how the waits are distributed." },
                            new Paragraph { Body = "Send a few more availability requests. Give the API time to export its next batch of measurements. If the chart is empty, check that the selected time range includes your searches and that the API is still running." },
                            new Paragraph { Body = "Look for the route and status code dimensions, <code class='inline-code'>http.route</code> and <code class='inline-code'>http.response.status_code</code>. Where available, use them to isolate availability searches and compare <b>200</b> responses with <b>400</b> responses." },
                            new Paragraph { Body = "Think about the search we deliberately rejected. It skipped the table query, so it might finish faster. If we mix lots of those requests into a chart of successful searches, the average could improve while fewer customers get a useful answer." },
                            new Paragraph { Body = "A few clicks are enough to learn the dashboard. To decide whether the API can handle the Friday rush, we'll need a repeatable workload. In the next chapter, we'll explore two ways to give the API more resources." }
                        ]
                    },
                    new Block
                    {
                        Title = "Job interview question",
                        CssClass = "course-interview-block",
                        Paragraphs =
                        [
                            new Paragraph { Body = "A team reports that average response time improved after a release. At the same time, more customers say they can't search for tables. What would you check in the dashboard before calling the release a success?" },
                            new Paragraph { Body = "<details><summary style='cursor: pointer'><b>Reveal sample answer</b></summary><p>I'd isolate the availability route and compare similar periods before and after the release. I'd check how many requests succeeded, how many returned errors and how long the successful searches took.</p><p>If I saw more fast <b>400</b> responses, I'd note the trace IDs of a rejected search and a successful one in <b>Traces</b>, then compare their database commands in <b>Structured logs</b>. A validation change might be rejecting requests before the table query runs. That could bring down the overall average even though fewer searches succeed.</p></details>" }
                        ]
                    }
                ]
            },
            new Article
            {
                Id = 500509,
                CourseId = CourseId,
                CourseDisplayId = 10,
                Title = "Vertical and Horizontal Scaling",
                Slug = "introduction-to-scalability-vertical-and-horizontal-scaling",
                Description = "Decide when to upgrade an API server, when to add more instances and when to investigate the shared database.",
                Area = Area.Course,
                ExperiencePoints = 1,
                Blocks =
                [
                    new Block
                    {
                        Paragraphs =
                        [
                            new Paragraph { Body = "The Friday promotion is back. Last time, customers sent <b style='color: var(--mud-palette-error)'>100 searches per second</b> at the busiest point. This time, marketing expects <b style='color: var(--mud-palette-error)'>200</b>. You have enough budget to upgrade the API server or rent a second one. Which would you choose?" },
                            new Paragraph { Body = "Before you spend anything, think back to the <b>Aspire dashboard</b>. A slow search tells you a customer waited. What else would you want to know before deciding which part of the system needs more resources?" }
                        ]
                    },
                    new Block
                    {
                        Title = "Vertical scaling — give one server more resources",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Imagine the API runs on a server with <b style='color: var(--mud-palette-error)'>2 virtual CPUs</b> and <b style='color: var(--mud-palette-error)'>4 GB of memory</b>. During the rush, both CPUs are busy processing searches. The database is responding quickly, but the API is struggling to keep up." },
                            new Paragraph { Body = "One option is to move the API to a machine with <b style='color: var(--mud-palette-error)'>4 virtual CPUs</b> and <b style='color: var(--mud-palette-error)'>8 GB of memory</b>. Increasing the resources available to one machine is called <b>vertical scaling</b>, or <b>scaling up</b>." },
                            ArticleHelper.Picture("scaling-up.svg", "Before and after scaling up. One API server doubles its CPU and memory while SQL Server stays unchanged."),
                            new Paragraph { Body = "The appeal is simplicity. You still have one copy of the application to deploy and monitor. If CPU was limiting the number of searches you could process at once, the extra cores may help. You'll need to repeat the same workload to see how much capacity you gained." },
                            new Paragraph { Body = "There are limits. Larger machines can become expensive, and some upgrades require a restart. If that one server goes offline, who's going to handle the next search?" }
                        ]
                    },
                    new Block
                    {
                        Title = "Horizontal scaling — run more copies of the API",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Instead of buying a larger machine, you could start another copy of the same API on a second server. Each running copy is called an <b>instance</b>. Adding instances to share the work is called <b>horizontal scaling</b>, or <b>scaling out</b>." },
                            new Paragraph { Body = "Here's how the system might look if the promotion grows again and we add a third instance. Follow one search from the top of the diagram to the database." },
                            ArticleHelper.Picture("scaling-out.svg", "A load balancer routes each search to one of three API instances. All three use the same SQL Server database."),
                            new Paragraph { Body = "A <b>load balancer</b> receives the request and chooses one instance to handle it. If your search goes to API 2, the other two instances are free to serve other customers. The arrows show possible paths. Your search runs just once." },
                            new Paragraph { Body = "A load balancer can use <b>health checks</b> to stop sending requests to an unhealthy instance. The others can keep serving customers if they have enough spare capacity. In return, you now have several copies to deploy, monitor and keep up to date." }
                        ]
                    },
                    new Block
                    {
                        Title = "What if your next request goes to a different server?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Suppose API 1 confirms your reservation for Table B. A moment later, you open the confirmation page. The load balancer sends <code class='inline-code'>GET /reservations/{id}</code> to API 3. How does API 3 know what you booked?" },
                            new Paragraph { Body = "If API 1 had saved the booking only in a C# list in its own memory, API 3 wouldn't find it. In our starter, the controller saves the reservation through <b>EF Core</b>. As long as every instance connects to the same database, any of them can look up the booking by ID." },
                            new Paragraph { Body = "This is what we mean by a <b>stateless API</b>. The next request includes what the server needs to handle it, and any lasting information is available outside the individual API process. Customers don't depend on getting the same server twice." },
                            new Paragraph { Body = "There's one detail to watch in our project. <b>SQL Server LocalDB</b> runs locally. If we copied our starter to three separate machines with the current connection string, each would look for its own local database. The diagram assumes we've configured all three to use one shared database." }
                        ]
                    },
                    new Block
                    {
                        Title = "Would a second API server help?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Let's try a different Friday rush. The following numbers are examples. Both API servers together can process <b style='color: var(--mud-palette-error)'>200 searches per second</b>, but the shared database can only support <b style='color: var(--mud-palette-error)'>120 searches per second</b> for this workload. Customers are sending <b style='color: var(--mud-palette-error)'>180 searches per second</b>." },
                            new Paragraph { Body = "If we add a third API server, how many more searches can the system finish each second? Take a moment to trace the path through the diagram again." },
                            new Paragraph { Body = "With the database already at capacity, we'd still finish about <b style='color: var(--mud-palette-error)'>120 searches per second</b>. If nothing times out or gets rejected, the backlog grows by <b style='color: var(--mud-palette-error)'>60 searches every second</b>. After just <b style='color: var(--mud-palette-error)'>10 seconds</b>, that's <b style='color: var(--mud-palette-error)'>600 unfinished searches</b> more than we started with." },
                            new Paragraph { Body = "Before renting another API server, I'd compare database command timings during quiet and busy periods, then check database resource usage. The <b>Structured logs</b> you explored in Chapter 9 give you a starting point for that investigation." }
                        ]
                    },
                    new Block
                    {
                        Title = "How would you choose?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Go back to the original decision. If the API is short on CPU and a larger machine fits the budget, scaling up may be the simplest way to handle the promotion. If the restaurant also needs to keep accepting bookings while an API server is offline, there's a reason to consider multiple instances even when one larger machine could handle the traffic." },
                            new Paragraph { Body = "To compare costs, run the same mix of searches and bookings against both setups. Find the highest rate each can sustain while meeting our target of <b style='color: var(--mud-palette-error)'>99 out of 100 searches</b> returning a correct result within <b style='color: var(--mud-palette-error)'>one second</b>. Then compare the cost of the setups that passed, including the load balancer." },
                            new Paragraph { Body = "We've been taking marketing's estimate of <b style='color: var(--mud-palette-error)'>200 searches per second</b> for granted. In the next chapter, we'll work out how to estimate that number ourselves from the size of the audience and how customers use the app." }
                        ]
                    },
                    new Block
                    {
                        Title = "Job interview question",
                        CssClass = "course-interview-block",
                        Paragraphs =
                        [
                            new Paragraph { Body = "We have two identical API servers behind a load balancer. Each can handle <b style='color: var(--mud-palette-error)'>100 searches per second</b> while meeting our response time target. We expect <b style='color: var(--mud-palette-error)'>150 searches per second</b> on Friday. A teammate says we can take one server offline for maintenance during the rush. Would you agree?" },
                            new Paragraph { Body = "<details><summary style='cursor: pointer'><b>Reveal sample answer</b></summary><p>I'd schedule the maintenance outside the rush. With one server offline, the remaining server would receive 150 searches per second. That's 50 more per second than it can handle while meeting our target. The load balancer can redirect traffic, but it can't give that server more capacity.</p><p>If maintenance has to happen then, I'd bring a third instance online first. I'd test that the two remaining instances and the shared database can handle the expected traffic together before taking a server out of rotation.</p></details>" }
                        ]
                    }
                ]
            },
            new Article
            {
                Id = 500510,
                CourseId = CourseId,
                CourseDisplayId = 11,
                Title = "Capacity Estimation",
                Slug = "introduction-to-scalability-capacity-estimation",
                Description = "Estimate Friday's peak traffic, booking volume and database growth, then turn those estimates into a load test plan.",
                Area = Area.Course,
                ExperiencePoints = 1,
                Blocks =
                [
                    new Block
                    {
                        Paragraphs =
                        [
                            new Paragraph { Body = "In Chapter 10, marketing told us to expect <b style='color: var(--mud-palette-error)'>200 searches per second</b>. Imagine asking how they got that number and hearing, <b>“We were hoping you could tell us!”</b>" },
                            new Paragraph { Body = "You know the promotion will go out to <b style='color: var(--mud-palette-error)'>10,000 customers</b> at noon. What else would you ask before deciding whether the API is ready? Take a minute to come up with two questions." },
                            new Paragraph { Body = "I'd start with how many people are likely to open the link in the first minute and how many times each person will search. Those two answers can turn a mailing list into a workload we can test." }
                        ]
                    },
                    new Block
                    {
                        Title = "Start with an ordinary day",
                        Paragraphs =
                        [
                            new Paragraph { Body = "<b>Capacity estimation</b> starts with a rough calculation of how much work a system will need to handle. You'll also hear this called a <b>back-of-the-envelope calculation</b>. The numbers in this chapter are estimates for our fictional platform. We'll make our assumptions explicit so we can change them later." },
                            new Paragraph { Body = "Suppose <b style='color: var(--mud-palette-error)'>28,800 people</b> use the platform on a typical day. We call them <b>daily active users</b>. If each person searches three times, how many availability requests reach our API?" },
                            new Paragraph { Body = "<b style='color: var(--mud-palette-error)'>28,800 people × 3 searches = 86,400 searches per day</b>" },
                            new Paragraph { Body = "There are <b style='color: var(--mud-palette-error)'>86,400 seconds</b> in a day. Divide the number of searches by the number of seconds and you get an average of <b style='color: var(--mud-palette-error)'>1 search per second</b>." },
                            new Paragraph { Body = "Would you be comfortable testing our restaurant API at that rate? Think about how many people look for dinner at three in the morning compared with six in the evening." }
                        ]
                    },
                    new Block
                    {
                        Title = "Where did 200 searches per second come from?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Let's zoom in on the Friday promotion. Marketing expects <b style='color: var(--mud-palette-error)'>40%</b> of the people who receive the link to start searching in the first minute. Assume each of them makes three searches during that minute, perhaps comparing 6:30, 7:00 and 7:30 pm." },
                            new Paragraph { Body = "<b>How many people?</b><br><b style='color: var(--mud-palette-error)'>10,000 × 0.40 = 4,000 customers</b>" },
                            new Paragraph { Body = "<b>How many searches?</b><br><b style='color: var(--mud-palette-error)'>4,000 × 3 = 12,000 searches</b>" },
                            new Paragraph { Body = "<b>How many searches per second?</b><br><b style='color: var(--mud-palette-error)'>12,000 ÷ 60 = 200 searches per second</b>" },
                            new Paragraph { Body = "There's our number. It's the average rate during the first minute of the promotion. We still don't know how busy the single busiest second will be. We also need to add traffic from people who were already using the platform." }
                        ]
                    },
                    new Block
                    {
                        Title = "Your turn — what if everyone clicks at once?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Suppose half of those <b style='color: var(--mud-palette-error)'>12,000 searches</b> arrive in the first <b style='color: var(--mud-palette-error)'>10 seconds</b>. The rest arrive over the following <b style='color: var(--mud-palette-error)'>50 seconds</b>. Grab a calculator and work out the rate for each part of the minute before opening the answer." },
                            new Paragraph { Body = "<details><summary style='cursor: pointer'><b>Check your calculation</b></summary><p>During the first ten seconds, we get <b style='color: var(--mud-palette-error)'>6,000 ÷ 10 = 600 searches per second</b>. During the remaining fifty seconds, we get <b style='color: var(--mud-palette-error)'>6,000 ÷ 50 = 120 searches per second</b>.</p><p>The total is still 12,000. A test that sends a steady 200 searches per second would miss a burst three times that size.</p></details>" },
                            new Paragraph { Body = "If the API can finish <b style='color: var(--mud-palette-error)'>200 searches per second</b>, it falls behind by <b style='color: var(--mud-palette-error)'>400 per second</b> during the burst. Assuming no requests fail or time out, that's <b style='color: var(--mud-palette-error)'>4,000 unfinished searches</b> after ten seconds. Customers who click after the burst can still find themselves at the back of a long queue." }
                        ]
                    },
                    new Block
                    {
                        Title = "How many searches turn into bookings?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "A search reads availability. A booking changes it. We need to estimate both because a test made up entirely of searches would never exercise the code that saves a reservation." },
                            new Paragraph { Body = "Suppose <b style='color: var(--mud-palette-error)'>5%</b> of the <b style='color: var(--mud-palette-error)'>4,000 customers</b> who clicked submit one booking request each. For simplicity, assume they all do so in the same minute. How many times will our API receive <code class='inline-code'>POST /reservations</code>?" },
                            new Paragraph { Body = "<b style='color: var(--mud-palette-error)'>4,000 × 0.05 = 200 booking attempts</b>" },
                            new Paragraph { Body = "That's about <b style='color: var(--mud-palette-error)'>3.3 booking attempts per second</b>. Compare <b style='color: var(--mud-palette-error)'>12,000 searches</b> with <b style='color: var(--mud-palette-error)'>200 booking attempts</b> and you get a <b>read-to-write ratio</b> of <b style='color: var(--mud-palette-error)'>60 to 1</b> for these two endpoints." },
                            new Paragraph { Body = "Notice what we counted. The percentage applies to customers, so multiplying it by the number of searches would triple our estimate. And a booking attempt can end in a conflict. We can't assume every attempt creates a row in <b>SQL Server</b>." }
                        ]
                    },
                    new Block
                    {
                        Title = "How fast will the database grow?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "For storage, let's look at confirmed bookings across the whole platform on a typical day. Imagine <b style='color: var(--mud-palette-error)'>100 restaurants</b> each accept <b style='color: var(--mud-palette-error)'>30 reservations per day</b>. How long will it take us to collect a million reservations?" },
                            new Paragraph { Body = "<b style='color: var(--mud-palette-error)'>100 × 30 = 3,000 new reservations per day</b><br><b style='color: var(--mud-palette-error)'>1,000,000 ÷ 3,000 ≈ 333 days</b>" },
                            new Paragraph { Body = "Remember what happens when a customer cancels? Our API changes the status and keeps the row. That means cancelled bookings still occupy space." },
                            new Paragraph { Body = "For a rough estimate, assume each reservation row takes <b style='color: var(--mud-palette-error)'>200 bytes</b>. That's a planning assumption we can check against our database later. After one year at the same rate, we'd have <b style='color: var(--mud-palette-error)'>1,095,000 rows</b>, using about <b style='color: var(--mud-palette-error)'>219 MB</b> for the row data alone." },
                            new Paragraph { Body = "We'd need additional space for indexes, other tables, transaction logs and backups. If the number of restaurants doubles next year and bookings per restaurant stay the same, the amount of new reservation data we add each day doubles too." }
                        ]
                    },
                    new Block
                    {
                        Title = "Turn the estimate into a test",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Here's what I'd put in our first test plan. Start with a database containing about <b style='color: var(--mud-palette-error)'>one million reservations</b>. Run a steady workload of <b style='color: var(--mud-palette-error)'>200 searches per second</b> for one minute. Then repeat with <b style='color: var(--mud-palette-error)'>600 per second</b> for ten seconds and <b style='color: var(--mud-palette-error)'>120 per second</b> for the next fifty. Use the same search inputs and starting data for both runs." },
                            new Paragraph { Body = "Keep the booking workload the same in both runs. For this exercise, spread <b style='color: var(--mud-palette-error)'>200 booking attempts</b> across each minute. We're isolating the promotion traffic so we can see what changes when the searches arrive in a burst." },
                            new Paragraph { Body = "Our target is for at least <b style='color: var(--mud-palette-error)'>99 out of every 100 searches</b> to return a correct result within <b style='color: var(--mud-palette-error)'>one second</b>. Count failures and timeouts as misses. Out of <b style='color: var(--mud-palette-error)'>12,000 searches</b>, how many can miss the target?" },
                            new Paragraph { Body = "We can afford at most <b style='color: var(--mud-palette-error)'>120 misses</b>. Now we have a clear way to judge each run. We still need to measure how much work one API instance can handle before we can recommend a server count." },
                            new Paragraph { Body = "In the next chapter, we'll use <b>Bogus</b> to generate the data for our experiments. Now you know why we're aiming for a million reservations. That's roughly a year of business for our restaurants." }
                        ]
                    },
                    new Block
                    {
                        Title = "Job interview question",
                        CssClass = "course-interview-block",
                        Paragraphs =
                        [
                            new Paragraph { Body = "A restaurant chain expects <b style='color: var(--mud-palette-error)'>6,000 customers</b> to search during a five-minute promotion. Each customer is likely to search twice. Your teammate suggests testing at <b style='color: var(--mud-palette-error)'>40 searches per second</b>. How would you check that estimate, and what would you ask before signing off?" },
                            new Paragraph { Body = "<details><summary style='cursor: pointer'><b>Reveal sample answer</b></summary><p>The arithmetic works. Six thousand customers making two searches each gives us <b style='color: var(--mud-palette-error)'>12,000 searches</b> over <b style='color: var(--mud-palette-error)'>300 seconds</b>, or <b style='color: var(--mud-palette-error)'>40 searches per second</b> on average.</p><p>I'd ask how quickly people responded to previous promotions and how much other traffic we expect at that time. If half the searches arrive in the first minute, that's <b style='color: var(--mud-palette-error)'>100 searches per second</b> from the promotion alone. I'd test that burst alongside normal traffic and check how many searches meet our response time and correctness target.</p></details>" }
                        ]
                    }
                ]
            },
            new Article
            {
                Id = 500511,
                CourseId = CourseId,
                CourseDisplayId = 12,
                Title = "Generating Large Datasets with Bogus",
                Slug = "introduction-to-scalability-generating-large-datasets-with-bogus",
                Description = "Generate a million reservations in a separate local database and check the results with two predictable searches.",
                Area = Area.Course,
                ExperiencePoints = 1,
                Blocks =
                [
                    new Block
                    {
                        Paragraphs =
                        [
                            new Paragraph { Body = "<a href='https://github.com/TheCSharpAcademy/TCSA.SystemsDesign.Scalability.RestaurantAPI/archive/refs/tags/aspire.zip'><b>Download the Aspire project (ZIP)</b></a>. If you followed Chapter 8 and can see the API in the <b>Aspire dashboard</b>, keep working in your existing solution." },
                            new Paragraph { Body = "The README in the <code class='inline-code'>aspire</code> ZIP still describes the earlier starter project. Aspire is already configured in this download. Follow the steps below to add the seeder." },
                            new Paragraph { Body = "Our restaurant platform has a grand total of five tables. That's enough to catch a booking mistake, but it won't tell us much about searching through a year's worth of reservations. Let's give our API the workload we estimated in Chapter 11." },
                            new Paragraph { Body = "By the end of this chapter, your local database will contain <b style='color: var(--mud-palette-error)'>100 restaurants</b>, <b style='color: var(--mud-palette-error)'>5,000 tables</b>, <b style='color: var(--mud-palette-error)'>100,000 customers</b> and <b style='color: var(--mud-palette-error)'>1,000,000 reservations</b>. You'll also have a search with a known answer so you can check that the API still works." }
                        ]
                    },
                    new Block
                    {
                        Title = "Install Bogus",
                        Paragraphs =
                        [
                            new Paragraph { Body = "<b>Bogus</b> is a .NET library that generates fictional data. We'll use it for restaurant names, customer names and party sizes. We'll choose the dates and time slots ourselves so we can guarantee that no two parties have the same table at the same time." },
                            new Paragraph { Body = "Stop <b>AppHost</b>. Open a terminal in the folder containing the solution file and run this command. It installs Bogus in the API project." },
                            new Paragraph { IsCode = true, Body = "dotnet add TCSA.SystemsDesign.Scalability.RestaurantAPI package Bogus --version 35.6.5" },
                            new Paragraph { Body = "We'll use a fixed random seed and a fixed starting date. With the same package version, seed and order of calls, you can reproduce the same sample values. That makes it easier to compare experiments." }
                        ]
                    },
                    new Block
                    {
                        Title = "Give the experiment its own database",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Open <b>Program.cs</b> in the API project. Find the line that sets the database name to <code class='inline-code'>TcsaRestaurantStarter</code>. Replace just that line with the following code." },
                            new Paragraph { IsCode = true, Body = "var database = \"TcsaRestaurantScaleLab\";\nvar seedLab = builder.Environment.IsDevelopment()\n    && builder.Configuration.GetValue<bool>(\"SeedLab\");\n\nif (seedLab)\n{\n    builder.Logging.AddFilter(\"Microsoft.EntityFrameworkCore.Database.Command\", LogLevel.Warning);\n}" },
                            new Paragraph { Body = "Keep the existing <b>Testing</b> block and the connection string below it. Check that the server is <code class='inline-code'>(localdb)\\MSSQLLocalDB</code>. Use only this local practice database. The new name leaves your original bookings alone. The logging filter keeps the terminal from printing a million inserts during seeding." },
                            new Paragraph { Body = "Inside the existing migration block, replace the line <code class='inline-code'>await db.Database.MigrateAsync();</code> with the snippet below. Keep the migration call exactly once." },
                            new Paragraph { IsCode = true, Body = "await db.Database.MigrateAsync();\n\nif (seedLab)\n{\n    await LabSeeder.SeedAsync(db);\n\n    return;\n}" },
                            new Paragraph { Body = "We'll pass a flag when we want to generate data. The API will apply its migrations, run the seeder and exit. When we launch AppHost normally, the API will use the populated database without running the seeder again." }
                        ]
                    },
                    new Block
                    {
                        Title = "Start with the totals",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Create <b>Data/LabSeeder.cs</b> in the API project. Paste the code below. We'll add three helper methods inside this class in the next steps." },
                            new Paragraph { IsCode = true, Body = "using Bogus;\nusing Microsoft.EntityFrameworkCore;\nusing RestaurantApi.Models;\n\nnamespace RestaurantApi.Data;\n\npublic static class LabSeeder\n{\n    public static async Task SeedAsync(RestaurantDbContext db)\n    {\n        var connection = db.Database.GetDbConnection();\n\n        if (connection.DataSource != @\"(localdb)\\MSSQLLocalDB\" ||\n            connection.Database != \"TcsaRestaurantScaleLab\")\n        {\n            throw new InvalidOperationException(\"Expected the local scale lab database.\");\n        }\n\n        if (await db.Restaurants.CountAsync() != 2 ||\n            await db.Tables.CountAsync() != 5 ||\n            await db.Customers.CountAsync() != 3 ||\n            await db.Reservations.CountAsync() != 3)\n        {\n            throw new InvalidOperationException(\"Expected a fresh lab with only the starter rows.\");\n        }\n\n        var fake = new Faker(\"en\") { Random = new Randomizer(42) };\n        await using var transaction = await db.Database.BeginTransactionAsync();\n\n        await AddRestaurantsAsync(db, fake);\n        await AddCustomersAsync(db, fake);\n        await AddReservationsAsync(db, fake);\n\n        Console.WriteLine($\"Restaurants: {await db.Restaurants.CountAsync()}\");\n        Console.WriteLine($\"Tables: {await db.Tables.CountAsync()}\");\n        Console.WriteLine($\"Customers: {await db.Customers.CountAsync()}\");\n        Console.WriteLine($\"Reservations: {await db.Reservations.CountAsync()}\");\n\n        await transaction.CommitAsync();\n    }\n}" },
                            new Paragraph { Body = "Why check for three reservations instead of zero? The initial migration inserts the Chapter 5 examples even in a brand-new database. The guard stops a second run from adding another million records. The transaction lets the database roll back the new rows if a batch fails before we commit." }
                        ]
                    },
                    new Block
                    {
                        Title = "Give every restaurant 50 tables",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Paste this method inside <b>LabSeeder</b>, just before the final closing brace. We'll save the restaurants first so that <b>SQL Server</b> assigns their IDs before we use them as foreign keys." },
                            new Paragraph { IsCode = true, Body = "private static async Task AddRestaurantsAsync(RestaurantDbContext db, Faker fake)\n{\n    for (var i = 3; i <= 100; i++)\n    {\n        db.Restaurants.Add(new Restaurant\n        {\n            Name = $\"{fake.Company.CompanyName()} Kitchen {i}\",\n            OpensAt = new TimeOnly(17, 0),\n            ClosesAt = new TimeOnly(22, 0)\n        });\n    }\n\n    await db.SaveChangesAsync();\n    db.ChangeTracker.Clear();\n\n    var ids = await db.Restaurants.OrderBy(r => r.Id).Select(r => r.Id).ToListAsync();\n    var counts = await db.Tables.GroupBy(t => t.RestaurantId)\n        .Select(g => new { Id = g.Key, Count = g.Count() })\n        .ToDictionaryAsync(g => g.Id, g => g.Count);\n\n    foreach (var id in ids)\n    {\n        var existing = counts.GetValueOrDefault(id);\n\n        for (var number = existing + 1; number <= 50; number++)\n        {\n            db.Tables.Add(new Table\n            {\n                RestaurantId = id,\n                Label = $\"T{number:00}\",\n                Capacity = fake.PickRandom(2, 4, 6)\n            });\n        }\n    }\n\n    await db.SaveChangesAsync();\n    db.ChangeTracker.Clear();\n}" },
                            new Paragraph { Body = "The first restaurant already has four tables, so it gets <b style='color: var(--mud-palette-error)'>46 more</b>. The second gets <b style='color: var(--mud-palette-error)'>49 more</b>. Every new restaurant gets <b style='color: var(--mud-palette-error)'>50</b>. That gives us exactly <b style='color: var(--mud-palette-error)'>5,000 tables</b>. The original A and B labels stay intact, but searches against the larger dataset will now return more options." }
                        ]
                    },
                    new Block
                    {
                        Title = "Generate customers in batches",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Add the next method inside the same class. Each customer gets a fictional name and a unique email address. Two customers can have the same name without sharing an email address." },
                            new Paragraph { IsCode = true, Body = "private static async Task AddCustomersAsync(RestaurantDbContext db, Faker fake)\n{\n    for (var i = 4; i <= 100_000; i++)\n    {\n        db.Customers.Add(new Customer\n        {\n            Name = fake.Name.FullName(),\n            Email = $\"guest{i}@example.com\"\n        });\n\n        if (i % 5_000 == 0)\n        {\n            await db.SaveChangesAsync();\n            db.ChangeTracker.Clear();\n        }\n    }\n}" },
                            new Paragraph { Body = "After each batch, <code class='inline-code'>SaveChangesAsync()</code> sends the inserts to the database. <code class='inline-code'>ChangeTracker.Clear()</code> tells <b>EF Core</b> it can stop tracking those objects. This keeps the number of tracked entities small as the dataset grows. The transaction is still open, so keep an eye on local disk space too." }
                        ]
                    },
                    new Block
                    {
                        Title = "Generate a million reservations",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Here's the trick. Give each table one booking per day for <b style='color: var(--mud-palette-error)'>200 days</b>. That makes <b style='color: var(--mud-palette-error)'>5,000 × 200 = 1,000,000</b> possible bookings. We'll skip the last three because the migration already supplied three reservations on a different date." },
                            new Paragraph { Body = "On the first day, alternate between <b style='color: var(--mud-palette-error)'>5 pm</b> and <b style='color: var(--mud-palette-error)'>7 pm</b>. On the second day, swap the times. This gives us a predictable mix of occupied and available tables. Paste this last method inside <b>LabSeeder</b>." },
                            new Paragraph { IsCode = true, Body = "private static async Task AddReservationsAsync(RestaurantDbContext db, Faker fake)\n{\n    var tables = await db.Tables.AsNoTracking()\n        .OrderBy(t => t.RestaurantId).ThenBy(t => t.Label)\n        .ToListAsync();\n    var customerIds = await db.Customers.OrderBy(c => c.Id)\n        .Select(c => c.Id).ToListAsync();\n    var firstDay = new DateTime(2030, 1, 5);\n    var remaining = 1_000_000 - await db.Reservations.CountAsync();\n\n    for (var day = 0; remaining > 0; day++)\n    {\n        var batchSize = Math.Min(tables.Count, remaining);\n\n        for (var i = 0; i < batchSize; i++)\n        {\n            var table = tables[i];\n            var hour = (i + day) % 2 == 0 ? 17 : 19;\n            var start = firstDay.AddDays(day).AddHours(hour);\n            var customerIndex = (day * tables.Count + i) % customerIds.Count;\n\n            db.Reservations.Add(new Reservation\n            {\n                CustomerId = customerIds[customerIndex],\n                TableId = table.Id,\n                PartySize = fake.Random.Int(1, table.Capacity),\n                StartsAt = start,\n                EndsAt = start.AddMinutes(BookingRules.DurationMinutes),\n                Status = ReservationStatus.Confirmed\n            });\n        }\n\n        await db.SaveChangesAsync();\n        db.ChangeTracker.Clear();\n        remaining -= batchSize;\n        Console.WriteLine($\"Day {day + 1} saved. Rows remaining: {remaining}\");\n    }\n}" },
                            new Paragraph { Body = "We use actual customer and table IDs from the database. Each party fits its table, and each customer appears at most once per day. The schedule is deliberately regular. It's useful for checking correctness, but it doesn't simulate a Saturday night rush by itself." }
                        ]
                    },
                    new Block
                    {
                        Title = "Run the seeder once",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Keep <b>AppHost</b> stopped. From the solution folder, run the API directly with the development profile and the seed flag." },
                            new Paragraph { IsCode = true, Body = "dotnet run --project TCSA.SystemsDesign.Scalability.RestaurantAPI --launch-profile http -- --SeedLab=true" },
                            new Paragraph { Body = "The two dashes pass the final argument to our application. Generating a million rows with <b>EF Core</b> can take several minutes or longer. Wait for the process to finish successfully. The four totals should match the following output." },
                            new Paragraph { IsCode = true, Body = "Restaurants: 100\nTables: 5000\nCustomers: 100000\nReservations: 1000000" },
                            new Paragraph { Body = "If you see the fresh lab warning after a successful run, the guard is doing its job. Start AppHost normally without the seed flag. To repeat the exercise from scratch, use a new local database name in both <b>Program.cs</b> and the seeder's safety check. Leave the original database in place." }
                        ]
                    },
                    new Block
                    {
                        Title = "Can you predict the result?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Start <b>AppHost</b>, open <b>Scalar</b> and send an availability search for restaurant <b>1</b> on <b>2030-01-05</b> at <b style='color: var(--mud-palette-error)'>19:00</b> for <b style='color: var(--mud-palette-error)'>2 guests</b>. Before sending it, how many tables do you expect?" },
                            new Paragraph { Body = "<details><summary style='cursor: pointer'><b>Check your prediction</b></summary><p>Expect <b style='color: var(--mud-palette-error)'>25 available tables</b>. Every table seats at least two. Half the parties started at 5 pm and left at 6:30 pm. The other half are sitting down at 7 pm.</p><p>Change only the time to <b style='color: var(--mud-palette-error)'>20:30</b>. All <b style='color: var(--mud-palette-error)'>50 tables</b> should be available because the 7 pm bookings end exactly when the new meal begins.</p></details>" },
                            new Paragraph { Body = "Find both requests in <b>Traces</b> and compare their SQL commands in <b>Structured logs</b> using the trace IDs. Record the request and command durations. You've just searched through a million reservations. How much do those two clicks tell you about what happens when hundreds of customers search at once?" }
                        ]
                    },
                    new Block
                    {
                        Title = "Job interview question",
                        CssClass = "course-interview-block",
                        Paragraphs =
                        [
                            new Paragraph { Body = "You've generated <b style='color: var(--mud-palette-error)'>one million reservations</b> across <b style='color: var(--mud-palette-error)'>100 restaurants</b>, with exactly <b style='color: var(--mud-palette-error)'>10,000 reservations per restaurant</b>. Availability searches are fast. Is that enough to predict how they'll perform in production? What would you test next?" },
                            new Paragraph { Body = "<details><summary style='cursor: pointer'><b>Reveal sample answer</b></summary><p>No. In production, a few popular restaurants might account for a large share of the bookings. That uneven distribution is called <b>data skew</b>. Depending on how the database finds matching reservations, a search at a popular restaurant could take longer than one at a quieter venue.</p><p>I'd keep the total at one million and generate a second dataset with more bookings at a few restaurants. Then I'd repeat the same searches on both datasets and compare the timings for busy and quiet restaurants separately. An overall average could hide a slowdown at the busiest venues.</p></details>" }
                        ]
                    }
                ]
            },
            new Article
            {
                Id = 500512,
                CourseId = CourseId,
                CourseDisplayId = 13,
                Title = "Is Our API Ready for Production?",
                Slug = "introduction-to-scalability-is-our-api-ready-for-production",
                Description = "Record a baseline, revisit the Friday promotion and decide what evidence you need before promising the API can handle it.",
                Area = Area.Course,
                ExperiencePoints = 1,
                Blocks =
                [
                    new Block
                    {
                        Paragraphs =
                        [
                            new Paragraph { Body = "It's Friday morning again. The marketing team is about to send that half-price dinner offer to <b style='color: var(--mud-palette-error)'>10,000 customers</b>. Remember the question they asked in Chapter 1? <b>Can we handle it?</b>" },
                            new Paragraph { Body = "You now have a working reservation API, a database with <b style='color: var(--mud-palette-error)'>one million reservations</b> and a dashboard that lets you follow a search all the way down to the SQL commands. Before you give marketing an answer, let's take one last look at the evidence." },
                            new Paragraph { Body = "Want to compare your work with the completed solution? <a href='https://github.com/TheCSharpAcademy/TCSA.SystemsDesign.Scalability.RestaurantAPI/archive/refs/tags/seeded.zip'><b>Download the completed project (ZIP)</b></a>. It includes the seeding code. If you haven't generated the database yet, follow the README. If you already seeded it in Chapter 12, start AppHost normally." }
                        ]
                    },
                    new Block
                    {
                        Title = "Keep a record of one search",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Use the database you populated in Chapter 12. Start <b>AppHost</b> and open <b>Scalar</b>. Search restaurant <b>1</b> on <b>2030-01-05</b> at <b style='color: var(--mud-palette-error)'>19:00</b> for <b style='color: var(--mud-palette-error)'>2 guests</b>. With the original seeded data, you should get <b style='color: var(--mud-palette-error)'>25 available tables</b>." },
                            new Paragraph { Body = "Send the same search a few more times, waiting for each response before sending the next request. Keep the first result separate so you can see whether it took longer. If the table count is wrong, investigate that before comparing timings." },
                            new Paragraph { Body = "In <b>Traces</b>, record the duration and trace ID of each availability request. Switch to <b>Structured logs</b> and match each ID to its two <code class='inline-code'>Executed DbCommand</code> entries. Record the restaurant lookup and the table search separately." },
                            new Paragraph { Body = "Copy this checklist into your notes for each run. Use milliseconds throughout so you can compare the numbers at a glance." },
                            new Paragraph { IsCode = true, Body = "Run number:\nAvailable tables returned:\nHTTP request duration (ms):\nRestaurant lookup (ms):\nTable search (ms):\nTrace ID:" },
                            new Paragraph { Body = "Which part of the request changed most between your fastest and slowest runs? If the SQL timings barely moved, you have a reason to investigate what happened elsewhere in the request. You also have a baseline you can return to in the next course." }
                        ]
                    },
                    new Block
                    {
                        Title = "What can we tell marketing?",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Imagine your last search took <b style='color: var(--mud-palette-error)'>100 ms</b>. A teammate does some quick maths. There are <b style='color: var(--mud-palette-error)'>1,000 ms</b> in a second, so the API must be able to handle <b style='color: var(--mud-palette-error)'>10 searches per second</b>. Would you put that figure in a report?" },
                            new Paragraph { Body = "That calculation describes one client sending requests back to back, assuming each takes exactly the same time. The API can work on several requests at once. Those requests can also compete for CPU time and database connections, so the wait may change as more people search." },
                            new Paragraph { Body = "Here's how I'd answer marketing today. <b>We've checked that the search returns the expected tables against a million reservations. We still need to measure how many customers get a correct answer within one second during the rush.</b>" }
                        ]
                    },
                    new Block
                    {
                        Title = "Decide what a passing result looks like",
                        Paragraphs =
                        [
                            new Paragraph { Body = "In Chapter 11, we estimated that the promotion could generate <b style='color: var(--mud-palette-error)'>12,000 searches in one minute</b>. We came up with two ways that minute might unfold." },
                            new Paragraph { Body = "<b>Steady traffic</b><br>Send <b style='color: var(--mud-palette-error)'>200 searches per second</b> for <b style='color: var(--mud-palette-error)'>60 seconds</b>." },
                            new Paragraph { Body = "<b>A sudden rush</b><br>Send <b style='color: var(--mud-palette-error)'>600 searches per second</b> for the first <b style='color: var(--mud-palette-error)'>10 seconds</b>, then <b style='color: var(--mud-palette-error)'>120 per second</b> for the remaining <b style='color: var(--mud-palette-error)'>50 seconds</b>." },
                            new Paragraph { Body = "Both scenarios send the same number of searches. Which one do you expect to cause longer waits? Write down your prediction and one measurement that would make you change your mind." },
                            new Paragraph { Body = "Our target is for at least <b style='color: var(--mud-palette-error)'>99%</b> of searches to return a correct result within <b style='color: var(--mud-palette-error)'>one second</b>. For each scenario, that's at least <b style='color: var(--mud-palette-error)'>11,880 successful, on-time searches</b>. Count a timeout, a wrong result or a late response as a miss. Count each search only once." },
                            new Paragraph { Body = "Even a passing result would answer just one part of the production question. We'd still need to check what happens when two customers try to book the last table at the same time, or when a server goes offline during dinner service." }
                        ]
                    },
                    new Block
                    {
                        Title = "Next up — Load Testing with k6",
                        Paragraphs =
                        [
                            new Paragraph { Body = "When you started this course, you had a working endpoint and a question. Now you can describe the traffic you expect, explain why a fast average can hide slow searches and follow a single request from the API to its database commands. That's a good place to finish your first systems design course." },
                            new Paragraph { Body = "Keep your <b>Aspire</b> solution, seeded database and timing notes. In <b>Load Testing with k6</b>, we'll write a script that sends the searches for us. We'll start small, increase the traffic and compare what <b>k6</b> measures from the client's side with what <b>Aspire</b> shows inside the API." },
                            new Paragraph { Body = "For now, leave the availability query as it is. When the response times start to climb, we'll want to know exactly what changed between runs." }
                        ]
                    },
                    new Block
                    {
                        Title = "Job interview question",
                        CssClass = "course-interview-block",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Your API received <b style='color: var(--mud-palette-error)'>12,000 searches</b> during a one-minute test. The dashboard shows a p99 of <b style='color: var(--mud-palette-error)'>400 ms</b> for successful requests. The team says we met our goal of returning a correct answer within one second for 99% of all searches. Do you have enough information to agree?" },
                            new Paragraph { Body = "<details><summary style='cursor: pointer'><b>Reveal sample answer</b></summary><p>I'd ask how many searches failed or timed out. The chart only includes successful requests. If <b style='color: var(--mud-palette-error)'>200 searches</b> timed out, we'd already be over our allowance of <b style='color: var(--mud-palette-error)'>120 misses</b>, even if every other response was fast and correct.</p><p>I'd check the client results for all 12,000 searches and count how many returned the expected tables within one second. We need at least <b style='color: var(--mud-palette-error)'>11,880</b> to meet the goal. I'd also check that the test actually sent requests at the planned rate during the busiest part of the minute.</p></details>" }
                        ]
                    }
                ]
            },
            new Article
            {
                Id = 500513,
                CourseId = CourseId,
                CourseDisplayId = 14,
                Title = "Bonus Challenge: Build a Reservation Frontend",
                Slug = "introduction-to-scalability-build-a-reservation-frontend",
                Description = "Build a small booking interface and compare browser timings with API traces in Aspire.",
                Area = Area.Course,
                ExperiencePoints = 1,
                Blocks =
                [
                    new Block
                    {
                        Paragraphs =
                        [
                            new Paragraph { Body = "You've seen how long the API takes to find a table. How long does it take a customer to <b>see</b> the results after clicking Search?" },
                            new Paragraph { Body = "This challenge is <b>optional</b>. We won't assess visual design. If you're ready for <b>Load Testing with k6</b>, you can mark this chapter complete and move on." }
                        ]
                    },
                    new Block
                    {
                        Title = "Build the booking flow",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Create a frontend with <b>Blazor WebAssembly</b>, <b>React</b> or a framework of your choice. Register its development server in <b>AppHost</b> so you can start it alongside the existing API. Route browser requests through a development proxy or configure the API to allow your frontend's local origin." },
                            new Paragraph { Body = "Let customers choose a restaurant, date, time and party size, then search for tables. Use a sample customer ID to book a table. Keep the reservation ID from the response so the customer can view and cancel the booking." },
                            new Paragraph { Body = "Show a loading indicator while the search runs. Give customers different messages when no tables are available, when the API is unreachable and when someone else has booked their table." }
                        ]
                    },
                    new Block
                    {
                        Title = "Follow one click",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Find the frontend and API in the <b>Aspire dashboard</b>. Open the browser's <b>Developer Tools</b>, select <b>Network</b> and run one availability search. Record the duration of the availability request." },
                            new Paragraph { Body = "Find the matching request in <b>Traces</b>. Compare its duration with the browser timing, then use the trace ID to find the SQL commands in <b>Structured logs</b>. Which parts of the customer's wait happen outside the API?" },
                            new Paragraph { Body = "The Network timer stops before you know whether the results are visible. Record the search in the browser's <b>Performance</b> panel with screenshots enabled. Compare the click, the end of the request and the first frame showing the tables." },
                            new Paragraph { Body = "<b>Stretch challenge</b> — Add <a href='https://aspire.dev/dashboard/enable-browser-telemetry/' target='_blank' rel='noopener'>browser telemetry</a> with <b>OpenTelemetry</b>. Propagate the trace context to the API and find the browser and server spans in the same Aspire trace." }
                        ]
                    },
                    new Block
                    {
                        Title = "Job interview question",
                        CssClass = "course-interview-block",
                        Paragraphs =
                        [
                            new Paragraph { Body = "Your API responds in <b style='color: var(--mud-palette-error)'>100 ms</b>, but customers wait <b style='color: var(--mud-palette-error)'>two seconds</b> before seeing their results. What could explain the difference, and how would you investigate?" },
                            new Paragraph { Body = "<details><summary style='cursor: pointer'><b>Reveal sample answer</b></summary><p>I'd record one search in the browser and check where the delay falls. If the request starts late, I'd inspect the click handler for a timer or another request it's waiting on. If the transfer takes a long time, I'd check the response size and network timing.</p><p>If the data arrives quickly but the tables appear much later, I'd look for expensive work on the browser's main thread, such as sorting a large result set or rendering hundreds of rows. I'd repeat the same search after any change and measure the time from click to visible results.</p></details>" }
                        ]
                    }
                ]
            },
            ScalabilityGlossary.Create(CourseId)
        ]
    };
}
