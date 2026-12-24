# Phase 2: Resume upload and AI analysis

## What we built and why

| Part | Why |
|---|---|
| PDF and DOCX upload | One resume is the starting point for every later feature |
| Text extraction on our server | The user can see what software reads, and the AI only receives text |
| Gemini analysis with a fixed answer format | Results can be stored, displayed and later compared with jobs |
| A fact check after the AI answers | The AI must never add skills or employers the candidate does not have |

## New files

```
backend/src/
  JobFinder.Application/Resumes/    ResumeService (use cases), FactChecker, DTOs
  JobFinder.Infrastructure/Files/   LocalFileStorage, ResumeTextExtractor
  JobFinder.Infrastructure/Ai/      GeminiClient, GeminiResumeAnalyzer (prompt and answer format)
  JobFinder.API/Controllers/        ResumesController
frontend/src/
  pages/                            ResumesPage, ResumeDetailPage
  components/                       ResumeUpload, ResumeAnalysis, ScoreMeter
  services/resumeService.js
```

To use another AI provider, write another `IResumeAnalyzer` and register it in `JobFinder.Infrastructure/DependencyInjection.cs`.

## How it works

1. The API checks the size (5 MB), the extension and the first bytes of the file.
2. PdfPig or the Open XML SDK extracts the text. Scans without text are rejected with an explanation.
3. The original is stored under a random name in `App_Data/resumes`, which is not served by the web server or committed to Git.
4. The text goes to Gemini, which answers in a fixed JSON format.
5. `FactChecker` removes extracted names, skills, employers, qualifications, projects and certifications that do not occur in the resume text. Free-text comments and project descriptions are AI-written and are not checked this way.
6. The result is stored in `ResumeAnalysis`. Earlier results are kept.

## Database changes

None. Phase 1 already created `Resumes` and `ResumeAnalysis`.

## API endpoints

All of them need a signed-in user with the User role. Another user's resume is reported as 404.

| Method | URL | Purpose |
|---|---|---|
| GET | `/api/resumes` | Upload history with the latest scores |
| POST | `/api/resumes` | Upload (multipart form, field `file`) |
| GET | `/api/resumes/{id}` | Extracted text and latest analysis |
| POST | `/api/resumes/{id}/analyze` | Run the AI analysis (5 per minute per user) |
| GET | `/api/resumes/{id}/file` | Download the original |
| DELETE | `/api/resumes/{id}` | Delete the resume, its analyses and the file |

## Turn on the AI

1. Create a key at https://aistudio.google.com/apikey.
2. Store it outside the repository and restart the API:

```powershell
cd backend/src/JobFinder.API
dotnet user-secrets set "Gemini:ApiKey" "<your key>"
```

The model is `Gemini:Model` in `appsettings.json`. Without a key, upload and text extraction still work.

**Privacy:** the resume text, including contact details, is sent to Google. According to Google's pricing page, content sent on the free tier is used to improve its products, and content on the paid tier is not. The upload page tells users this. Requests are sent with `store: false`. Use the paid tier before inviting real users.

## Test it yourself

| Step | Expected result |
|---|---|
| Open **My resumes** and choose a PDF or DOCX | The resume page opens and shows the text that was read |
| With an API key set | Scores, strengths, gaps and suggestions appear within about a minute |
| Upload an image, or a text file renamed to `.pdf` | A message explains why it was refused |
| Delete the resume | It disappears from the list |

Run `dotnet test` in `backend`. The tests use a fake AI, so they need no key and send nothing to Google.
