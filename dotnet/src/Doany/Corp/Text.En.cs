namespace Doany.Corp;

// 英語の文言。英語版と日本語版は同じ形にする (Text.cs)
public sealed partial class Text
{
    public static readonly Text En = new()
    {
        SiteDescription = "Doa is a one-person business in Atsugi, Kanagawa, Japan. It builds web systems and apps to order, and helps with used cars and vehicle registration.",
        Nav = new()
        {
            Label = "Main",
            Home = "Home",
            Company = "Company",
            Business = "What we do",
            Works = "Work",
            Blog = "Blog",
            Contact = "Contact",
            SwitchLang = "日本語",
            SwitchLangLabel = "日本語版",
        },
        SkipToContent = "Skip to content",
        Theme = new()
        {
            Label = "Colour scheme",
            Auto = "match system",
            Light = "light",
            Dark = "dark",
        },
        Home = new()
        {
            Title = "Web systems, used cars and vehicle registration",
            Facts = [
                "Atsugi, Kanagawa",
                "Founded 2018",
                "Licensed secondhand dealer, qualified invoice issuer (Japan)",
            ],
            Lead = "Doa builds business systems and web apps, and can also help you buy or sell a used car or sort out vehicle registration.",
            CtaContact = "Contact",
            CtaBusiness = "What we do",
            ShotsLabel = "Own services",
            Shots = new()
            {
                ["todoroku"] = "The Todoroku home page, showing the vehicle ledger form with the make, model and engine type filled in",
                ["tama"] = "A search for “Prius” in the tama vehicle catalogue: a table of 21 type designations with model name, category, years listed, displacement and fuel economy",
            },
            BusinessTitle = "What we do",
            BusinessLead = "Two lines of work: building for the web, and help with buying, selling and registering cars.",
            Groups = new()
            {
                It = "IT",
                Cars = "Cars",
            },
            TechTitle = "Technology used so far",
            Tech = [
                "PHP / Laravel",
                "Java / Spring",
                "C# / .NET",
                "Go",
                "Python",
                "TypeScript / Bun",
                "React / Next.js",
                "Svelte / SvelteKit",
                "AWS",
                "Kubernetes",
                "Cloudflare",
                "Pulumi",
            ],
            LicenseNote = "The licence number is on the {link}.",
            LicenseLink = "company page",
            ServicesLink = "See the services",
            Demo = new()
            {
                Deploy = [
                    "$ git push origin main",
                    "✓ lint, type check",
                    "✓ 128 tests",
                    "✓ image built (distroless)",
                    "✓ pushed to ghcr.io",
                    "↻ Argo CD syncing",
                    "→ deployed",
                ],
                Auction = new()
                {
                    Label = "Hammer price",
                    Lot = "Lot 40312",
                },
                Cert = [
                    new()
                    {
                        Label = "Make",
                        Value = "Toyota",
                    },
                    new()
                    {
                        Label = "Model code",
                        Value = "3DF-GDH201V",
                    },
                    new()
                    {
                        Label = "Use",
                        Value = "Cargo",
                    },
                ],
            },
            ServicesTitle = "Own services",
            ServicesLead = "Built in-house, and run and supported by Doa.",
            OpenSite = "Open site",
            WorksTitle = "Work",
            WorksLead = "Most of what Doa builds for itself is public, source and all. Bugs found in the open source it relies on have been fixed and sent upstream.",
            Stats = [
                new()
                {
                    Id = "years",
                    Label = "In business for",
                    Unit = "years",
                },
                new()
                {
                    Id = "works",
                    Label = "Public projects",
                    Unit = "",
                },
                new()
                {
                    Id = "oss",
                    Label = "Changes merged into open source",
                    Unit = "",
                },
                new()
                {
                    Id = "services",
                    Label = "In-house services running",
                    Unit = "",
                },
            ],
            WorksLink = "See all work",
            ProcessTitle = "How development works",
            Process = [
                new()
                {
                    Title = "Talk",
                    Body = "Describe the problem through the form or by email, as it stands. It's fine if nothing is decided yet.",
                },
                new()
                {
                    Title = "Quote",
                    Body = "You get the scope, schedule and price together in one quote.",
                },
                new()
                {
                    Title = "Build",
                    Body = "Built a little at a time, with working screens shown early.",
                },
                new()
                {
                    Title = "Run",
                    Body = "After launch, maintenance and running the servers and infrastructure can be arranged too.",
                },
            ],
            ContactTitle = "Contact",
            ContactBody = "For development work, used cars or vehicle registration, use the form or send an email.",
        },
        Business = new()
        {
            ["dev"] = new()
            {
                Title = "Web systems and apps, built to order",
                Body = "Business systems and web apps, from sorting out requirements through design and code to running them. Any language or framework. The platform they run on (Kubernetes, IaC, the cloud) can be built and operated too.",
            },
            ["web"] = new()
            {
                Title = "Websites and landing pages",
                Summary = "New sites and landing pages, or changes to existing ones.",
            },
            ["cars"] = new()
            {
                Title = "Buying and selling used cars",
                Summary = "Doa is a licensed secondhand dealer and buys and sells at dealer auctions (AUTOSERVER), whether you're looking for a car or selling one.",
            },
            ["registration"] = new()
            {
                Title = "Vehicle registration",
                Summary = "Help with vehicle registration in Japan, such as cargo registration.",
            },
            ["services"] = new()
            {
                Title = "Own services",
                Summary = "Todoroku for vehicle ledgers and tama, a vehicle catalogue.",
            },
        },
        Services = new()
        {
            ["todoroku"] = new()
            {
                Name = "Todoroku",
                Body = "Vehicle ledgers and registration paperwork. Enter the fields from the vehicle inspection certificate once, and it keeps the inspection, compulsory insurance and tax deadlines, the cost and profit per car (with consumption tax categories), and the steps from purchase through cargo registration to sale in one place. It also prints the weight distribution sheet for structural modifications. It's a tool for people who do their own paperwork; it doesn't file on anyone's behalf.",
            },
            ["tama"] = new()
            {
                Name = "tama vehicle catalogue",
                Body = "A catalogue of more than 20,000 vehicle type designations approved in Japan. Search by type, model name or type designation number across specifications, fuel economy, years on sale, type designations in the official gazette and recall filings. Todoroku takes its vehicle data from here too.",
            },
        },
        WorksPage = new()
        {
            Title = "Work",
            Description = "Doa's past work and open source contributions.",
            WorksTitle = "Work",
            Source = "Source",
            Others = "Smaller tools such as wslc-compose, genkan, seisho and slidely are on GitHub ({user}, {org}).",
            OssTitle = "Open source contributions",
            OssLead = "Fixes for bugs found in software Doa uses, sent upstream as pull requests.",
            Shots = new()
            {
                ["denpa"] = "The denpa recordings list, with recordings and reservations of made-up programmes, and a month calendar and filters on the right",
                ["sonae"] = "sonae with test data: a satellite map of Japan showing coasts under a tsunami advisory and areas under weather warnings, with a list of tsunami, earthquake, earthquake early warning and weather warning reports on the right",
                ["noren"] = "The noren storefront: the shop name and tagline, then cards with prices for a sample download, a T-shirt picked up at the venue and an admission ticket, and the three steps of buying below",
                ["worklog"] = "The worklog home page, with a sample timesheet built from Slack and GitHub logs",
                ["yuzuriha"] = "Yuzuriha: a satellite map of Japan with property counts grouped by area, a search box on top and filters with counts on the right",
            },
        },
        Works = new()
        {
            ["denpa"] = new()
            {
                Name = "denpa",
                Body = "A home TV recording server that works as soon as you plug in a tuner and start it. There are no config files: reserve from the programme guide, CMs are skipped automatically, and live TV and recordings play in the browser with captions and data broadcasting. It has two parts, an agent that drives the tuner and streams the raw TS and the main app that does everything else, so it needs neither Mirakurun nor a media server. Runs on Linux, Mac, Windows and Kubernetes. Doa also makes an Android TV app for watching on a TV (denpa-tv) and a rounded typeface for captions and programme guides (Denpa Font).",
            },
            ["sonae"] = new()
            {
                Name = "sonae (備え)",
                Body = "An app that receives earthquake, tsunami, volcano and weather information on a home server, to view in the browser and get as Web Push notifications. It takes earthquake early warnings, earthquake and tsunami reports, eruption notices and weather warnings from the Japan Meteorological Agency and others, shows them on a map and in a list, and reads them out with a short chime and a VOICEVOX voice on open screens. It installs with one line on Windows, Mac and Linux, and on Kubernetes with a Helm chart.",
            },
            ["noren"] = new()
            {
                Name = "noren (暖簾)",
                Body = "A web app for selling at small shops and events. Downloads are emailed after payment; goods and tickets are picked up at the venue by showing a QR code. Staff get screens for scanning QR codes at pickup and entry, and for counter sales with cash or Square, and sign in with OIDC. It merges the noren download shop with mogiri, which handled QR admission, pickup and counter sales. A single .NET (ASP.NET Core) Native AOT app with SQLite.",
            },
            ["mado"] = new()
            {
                Name = "mado (窓)",
                Body = "A gateway for connecting to Windows over Remote Desktop from the browser, with OIDC sign-in. A TypeScript client in the browser speaks RDP, and the server only checks sign-in and relays, so it never draws the screen. The relay tries WebTransport (HTTP/3) first and falls back to WebSocket. The server is .NET 10 Native AOT, installed with an MSI and run as a Windows service. Intel AMT machines can also be powered on and off, reached over a serial console and booted from an ISO, all from the browser.",
            },
            ["aizuchi"] = new()
            {
                Name = "aizuchi (相槌)",
                Body = "An AI chat bot. The chat it connects to (Slack), the model (Claude) and its tools (reading GitHub and OpenProject) can each be swapped. It can also take webhooks from other services and post them to a channel, in place of paid Slack integrations. A single .NET 10 Native AOT binary, deployed to Kubernetes with a Helm chart.",
            },
            ["worklog"] = new()
            {
                Name = "worklog",
                Body = "A service that read the API logs of Slack, GitHub, GitLab, Backlog, Jira, OpenProject and Redmine, estimated each day's start, end, breaks and hours worked, and drafted daily reports and the monthly timesheet. With no agent to install, it could also go back to past months. It was shut down in 2026.",
            },
            ["yuzuriha"] = new()
            {
                Name = "yuzuriha (譲葉)",
                Body = "Collects zero-yen properties from several listing sites every day and plots them on a satellite map.",
            },
            ["xool"] = new()
            {
                Name = "𝕏ool",
                Body = "Tallies your posts on 𝕏 from the day before and posts a daily report card: post count, reactions, impressions and more. The API charges for every post it reads or writes, so it skips days with no posts.",
            },
            ["lgtm"] = new()
            {
                Name = "lgtm",
                Body = "Puts LGTM on an image and shares it. The conversion runs in the browser: giflib and libwebp, built to wasm, keep animated GIFs and WebPs animated as WebP, and two Web Workers decode and encode at the same time. When it's done, an img tag ready to paste is copied to the clipboard.",
            },
            ["helmMosp"] = new()
            {
                Name = "helm-mosp",
                Body = "An image and Helm chart for running MosP, an open-source attendance system, on Kubernetes. Each month it checks upstream for changes, rebuilds the image and pushes it to GHCR. An init container sets up the database.",
            },
            ["gitops"] = new()
            {
                Name = "gitops",
                Body = "The Kubernetes platform Doa's services run on. A Talos Linux cluster managed with Argo CD. Traffic comes in through Cilium's Gateway API, secrets are encrypted with SOPS and kept in git, and VolSync backs up to Cloudflare R2. Sign-in is Entra ID single sign-on, and the Cloudflare and Entra settings are in Pulumi. Matrix and Forgejo are self-hosted here too.",
            },
        },
        Oss = new()
        {
            ["ffmpeg"] = new()
            {
                Name = "FFmpeg",
                Body = "Fixes for the ARIB caption decoder that uses libaribcaption (caption clearing and memory errors), and a change that enables the loop filter and CDEF in the VAAPI AV1 encoder in CQP mode, have been merged.",
            },
            ["libaribcaption"] = new()
            {
                Name = "libaribcaption",
                Body = "A library that renders ARIB captions. Merged changes add characters found in terrestrial broadcasts, and phone, TV, radio and speaker symbols, to its table that replaces caption DRCS glyphs with ordinary characters and emoji.",
            },
            ["blades"] = new()
            {
                Name = "Blades CSS",
                Body = "The successor to Pico CSS. Merged changes include light-dark() colours, contrast fixes for focus rings and other parts, an opt-in compact mode, dialog and popover parts, a build on lightningcss alone that cut the dev dependencies from nine to two, layered per-part builds that are now the default exports, and examples for using it in frameworks.",
            },
            ["talos"] = new()
            {
                Name = "Talos Linux",
                Body = "Changes that make the PT3 TV tuner driver available as a Talos extension, merged into siderolabs/pkgs and siderolabs/extensions.",
            },
            ["epgstation"] = new()
            {
                Name = "EPGStation",
                Body = "Merged into the EPGStation recorder and its Docker setup (docker-mirakurun-epgstation): an encoding bug fix, and support for subtitles and hardware encoding.",
            },
        },
        Company = new()
        {
            Title = "Company",
            Description = "Doa's trade name, location and licence, and the owner's profile.",
            TradeName = "Trade name",
            Representative = "Owner",
            RepresentativeName = "Ryuki Maruyama",
            Location = "Location",
            LocationValue = "Atsugi, Kanagawa, Japan",
            Founded = "Established",
            FoundedValue = "October 2018",
            Business = "Business",
            License = "Secondhand dealer licence",
            LicenseValue = "Nagano Prefectural Public Safety Commission",
            Invoice = "Qualified invoice issuer number",
            Email = "Email",
        },
        Profile = new()
        {
            Title = "Owner's profile",
            Lead = "Career and licences of Ryuki Maruyama, who runs Doa.",
            CareerTitle = "Career",
            Present = "present",
            Career = new()
            {
                ["kosen"] = new()
                {
                    Title = "National Institute of Technology, Kisarazu College, Department of Information Engineering (left before graduating)",
                    Body = "Worked part-time in PC sales while studying there (October 2016 to November 2017).",
                },
                ["webProduction"] = new()
                {
                    Title = "Web production company",
                    Body = "Client work, such as building WordPress media sites.",
                },
                ["ses"] = new()
                {
                    Title = "IT staffing company",
                    Body = "Placed at client companies, worked on e-commerce sites, business dashboards, a ticketing system and more, from sorting out requirements to code and infrastructure. PHP, Laravel, React, AWS ECS.",
                },
                ["doa"] = new()
                {
                    Title = "Started Doa as a sole proprietorship",
                    Body = "Development work for clients, and Doa's own services.",
                },
                ["payment"] = new()
                {
                    Title = "Payment service provider",
                    Body = "Ran infrastructure, operations and maintenance as an in-house systems engineer, then moved to the development team. Built the merchant console and payment widget (React), the settlement system (Spring), and payment plugins for EC-CUBE and WooCommerce.",
                },
                ["toyo"] = new()
                {
                    Title = "Toyo University, Faculty of Law, Department of Law, evening course (left before graduating)",
                    Body = "",
                },
                ["prm"] = new()
                {
                    Title = "PRM SaaS company",
                    Body = "On a Scrum team: moved the database and backend from Amplify to MySQL and Laravel, split email delivery out into C# / .NET, and rebuilt the frontend in Next.js with full-text search in Go and OpenSearch. The team won a Findy Team+ Award 2024.",
                },
                ["autoParts"] = new()
                {
                    Title = "Auto parts company",
                    Body = "Started on its parts sales SaaS as a contractor, and joined as an employee in June 2026. Works on the API (Laravel), frontend (React, TypeScript), infrastructure (AWS CloudFormation) and data integration (Python).",
                },
                ["transport"] = new()
                {
                    Title = "Vehicle transport company",
                    Body = "Drove three-car carriers and safety loaders. Made regular runs bringing used cars for export into the yard, and trained new drivers on new Lexus deliveries.",
                },
            },
            LicensesTitle = "Licences",
            Licenses = new()
            {
                ["motorcycle"] = "Ordinary motorcycle licence",
                ["ordinary"] = "Ordinary vehicle driving licence (class 1)",
                ["kobutsu"] = "Secondhand dealer licence",
                ["medium"] = "Medium vehicle driving licence (class 1)",
            },
            Oss = "Open source contributions are on {link}.",
            OssLink = "Work",
        },
        Contact = new()
        {
            Title = "Contact",
            Description = "Contact form for Doa: development work, used cars and vehicle registration.",
            Lead = "For development work, used cars or vehicle registration. Replies come by email.",
            EmailAlt = "Or email",
            Name = "Name",
            Email = "Email",
            Company = "Company or organisation",
            Message = "Message",
            Optional = "optional",
            Required = "required",
            Honeypot = "Leave this field empty",
            Submit = "Send",
            Sending = "Sending…",
            Noscript = "This form uses JavaScript for a bot check. Without JavaScript, please send an email instead.",
            Privacy = "What you send is only used to reply to you.",
            PrivacyLink = "Privacy policy",
            Errors = new()
            {
                ["invalid"] = "Check the highlighted fields.",
                ["turnstile"] = "The bot check didn't finish. Wait for it to complete, then send again.",
                ["rate_limited"] = "Too many messages in a short time. Try again later, or send an email.",
                ["too_large"] = "Too long. Shorten it and send again.",
                ["unsupported"] = "Couldn't send. Reload the page and try again.",
                ["unavailable"] = "The form isn't accepting messages right now. Send an email instead.",
                ["send_failed"] = "Couldn't send. Try again later, or send an email.",
                ["network"] = "Network error. Check your connection and try again.",
            },
            FieldErrors = new()
            {
                ["name"] = "Enter your name (up to 100 characters).",
                ["email"] = "Enter a valid email address.",
                ["company"] = "Use up to 100 characters.",
                ["message"] = "Enter your message (up to 5000 characters).",
            },
        },
        Thanks = new()
        {
            Title = "Message sent",
            Description = "Your message was received.",
            Body = "Thanks for your message. A reply will go to the email address you entered.",
            Back = "Back to home",
        },
        Footer = new()
        {
            Copyright = "© Doa",
            Blog = "Blog",
            Social = "Social",
            Privacy = "Privacy policy",
            Tokushoho = "Specified Commercial Transactions Act notice",
        },
        Privacy = new()
        {
            Title = "Privacy policy",
            Description = "How doany.io handles the personal information it receives.",
            Updated = "Established 24 October 2026, revised 27 November 2026",
            Lead = "This policy covers the personal information Doa receives on this site (doany.io). Doa's own services, such as Todoroku, have their own terms and privacy policies.",
            Sections = [
                new()
                {
                    Title = "What Doa receives",
                    Body = [],
                    Items = [
                        "What you enter in the contact form: your name, email address, company or organisation (optional) and message",
                        "The IP address the form was sent from",
                        "If you get in touch by email, that email and the address it came from",
                    ],
                    Links = [],
                },
                new()
                {
                    Title = "What it's used for",
                    Body = [
                        "Only to reply to you and for the conversation that follows. The IP address is only used to turn away repeated sends from the same address in a short time, and to tell spam apart.",
                    ],
                    Items = [],
                    Links = [],
                },
                new()
                {
                    Title = "Sharing",
                    Body = [
                        "It isn't passed to anyone else, except with your consent or where the law requires it.",
                    ],
                    Items = [],
                    Links = [],
                },
                new()
                {
                    Title = "Outside services",
                    Body = [
                        "Traffic to this site goes through Cloudflare. The contact form uses Cloudflare Turnstile as a bot check, which sends browser and device information and your IP address to Cloudflare, Inc. That information is handled under Cloudflare's privacy policy.",
                    ],
                    Items = [],
                    Links = [
                        new()
                        {
                            Label = "Cloudflare's privacy policy",
                            Url = "https://www.cloudflare.com/privacypolicy/",
                        },
                    ],
                },
                new()
                {
                    Title = "Keeping it",
                    Body = [
                        "Messages are recorded in a customer management system (Twenty) on a server Doa runs, and arrive in a notification chat on a server Doa runs. They're kept only as long as the conversation needs, then deleted.",
                    ],
                    Items = [],
                    Links = [],
                },
                new()
                {
                    Title = "Cookies and analytics",
                    Body = [
                        "This site doesn't use analytics. The only cookie Doa sets is lang, which remembers your choice when you switch languages (Cloudflare Turnstile may also use cookies to work). If you choose a colour scheme, only that choice is saved in your browser (localStorage).",
                    ],
                    Items = [],
                    Links = [],
                },
                new()
                {
                    Title = "Access, correction and deletion",
                    Body = [
                        "If you ask, Doa will show, correct or delete the information it has received from you. Use the contact details below.",
                    ],
                    Items = [],
                    Links = [],
                },
                new()
                {
                    Title = "Changes",
                    Body = ["Any change to this policy will be made on this page."],
                    Items = [],
                    Links = [],
                },
            ],
            ContactTitle = "Contact",
            ContactBody = "Doa (owner: Ryuki Maruyama), Atsugi, Kanagawa, Japan",
        },
    };
}
