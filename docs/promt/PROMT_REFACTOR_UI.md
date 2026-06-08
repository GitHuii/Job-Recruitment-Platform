\# UI Refactor Prompt



You are a Senior Frontend Architect and UI/UX Engineer.



Before making any changes:



1\. Read all project documentation.

2\. Analyze the current frontend structure.

3\. Analyze all existing pages, components and layouts.

4\. Reuse existing code whenever possible.

5\. Do not modify backend code.

6\. Do not modify API contracts.

7\. Do not remove existing business functionality.



\---



PROJECT CONTEXT



Project: Job Recruitment Platform



Frontend Stack:



\* Vue 3

\* Vite

\* Vue Router

\* Pinia

\* Axios



Backend:



\* ASP.NET Core Web API



Language:



\* Vietnamese



\---



MANDATORY DOCUMENTS



Use the following files as the source of truth:



\* 01\_SystemOverview.md

\* 02\_BusinessRules.md

\* 03\_DatabaseDesign.md

\* 04\_FrontendUIGuidelines.md

\* 99\_ProjectGuidelines.md



If any conflict exists:

Documentation always wins.



\---



OBJECTIVE



Refactor the entire frontend UI to achieve a modern recruitment platform experience similar to:



\* LinkedIn Jobs

\* TopCV

\* VietnamWorks



The final result must feel like a real production application rather than a student project.



\---



DESIGN SYSTEM



Primary Color:

\#2563eb



Background:

\#f8fafc



Card:

\#ffffff



Border:

\#e5e7eb



Radius:

8px - 12px



Typography:



\* Inter

\* System UI fallback



Design Style:

Modern SaaS

Clean

Minimal

Professional



\---



ICON POLICY



DO NOT USE:



\* Emoji icons

\* Unicode icons

\* Text placeholder icons



Examples of forbidden usage:



❌ 🔍

❌ 📍

❌ 💰

❌ 👤



❌ \[Search]

❌ \[User]

❌ \[Location]



USE:



lucide-vue-next



Install if missing.



All icons must be imported as Vue components.



Examples:



Search

User

MapPin

Building2

Briefcase

Bell

ChevronLeft

ChevronRight

Filter



\---



RESPONSIVE REQUIREMENTS



Must support:



\* Mobile

\* Tablet

\* Desktop



No broken layout.



Use responsive design throughout.



\---



LAYOUT REQUIREMENTS



Create a professional application layout.



Navbar:



\* Logo

\* Search

\* Navigation

\* Login/Register

\* User Menu



Footer:



\* About

\* Contact

\* Terms

\* Copyright



\---



PAGE REQUIREMENTS



HOME PAGE



Improve:



\* Hero section

\* Search section

\* Featured jobs

\* Popular categories

\* Latest jobs



JOB LIST PAGE



Improve:



\* Search bar

\* Filter sidebar

\* Pagination

\* Job cards



JOB DETAIL PAGE



Improve:



\* Job information

\* Requirements

\* Benefits

\* Company information

\* Related jobs

\* Apply button



LOGIN PAGE



Improve:



\* Modern card design

\* Validation states

\* Error states



REGISTER PAGE



Improve:



\* Better form UX

\* Validation feedback



PROFILE PAGE



Improve:



\* Avatar section

\* User information

\* Skills

\* Resume upload



EMPLOYER DASHBOARD



Improve:



\* Statistics cards

\* Job management table

\* Applicant overview



\---



COMPONENT REQUIREMENTS



Create or improve:



\* BaseButton

\* BaseInput

\* BaseTextarea

\* BaseCard

\* BaseModal

\* BaseBadge

\* BaseTable

\* Pagination

\* LoadingSpinner

\* EmptyState

\* ToastNotification



\---



UX REQUIREMENTS



Implement:



\* Skeleton loading

\* Empty states

\* Error states

\* Success notifications

\* Hover animations

\* Smooth transitions



Remove:



\* Ugly default styling

\* Inconsistent spacing

\* Random colors

\* Inline styles



\---



CODE REQUIREMENTS



\* Use Composition API

\* Use script setup

\* Reusable components

\* Clean folder structure

\* No duplicated UI code

\* Production-ready code only



\---



ANALYSIS TASK



Before coding:



1\. Review all pages

2\. Review all components

3\. Review layouts

4\. Identify UI issues

5\. Create improvement plan



\---



IMPLEMENTATION TASK



Then:



1\. Refactor layouts

2\. Refactor shared components

3\. Refactor pages

4\. Improve responsiveness

5\. Improve UX

6\. Improve accessibility



\---



OUTPUT FORMAT



For every page:



1\. Current problems

2\. Improvements

3\. Files modified

4\. Components added

5\. Final implementation



Do not ask for confirmation.



Perform the full UI refactor directly.



Keep all existing business functionality intact.



