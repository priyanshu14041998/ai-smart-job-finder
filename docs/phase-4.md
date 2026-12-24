# Phase 4: Matching, tailored resumes and assistant

## Match percentage

`JobMatcher` compares the resume with the job without AI, so the same input always gives the same, explainable result.

| Part | Weight | Compared |
|---|---|---|
| Technical skills | 55 | Skills named in the job that the resume also names |
| Experience | 25 | Years from the preferences, or else from the AI analysis; 25 points less per missing year |
| Education | 10 | Whether the job mentions a degree and the resume has one |
| Location | 10 | Preferred locations; remote jobs always fit |

Unknown parts are left out. A job naming fewer than three skills cannot reach 100% on skills, and a job naming none gets no percentage. The result is an estimate, not a prediction of selection.

## Tailored resumes

1. The user picks a listed job or pastes any job description.
2. Gemini reorders and rewords the resume, and asks about missing requirements.
3. `TailoredContentChecker` removes skills, employers, qualifications, dates, numbers and technologies that neither the resume nor the user's answers contain, and lists what it removed.
4. The page shows the original next to the new version.
5. The PDF is available only after the user confirms that everything is true. New answers require a new confirmation.

**Limit:** the check works on names, numbers and technologies. It cannot detect a purely verbal exaggeration such as "led the team", which is why step 5 exists.

## Assistant

Chat about the resume, or prepare for an interview from a job's page. The last 20 messages, the newest resume and the chosen job are sent to Gemini. Conversations are stored in `AIConversationHistory`.

## New files

```
backend/src/
  JobFinder.Application/Tailoring/   TailoringService, TailoredContentChecker
  JobFinder.Application/Assistant/   AssistantService
  JobFinder.Infrastructure/Ai/GeminiResumeTailor.cs
  JobFinder.Infrastructure/Files/ResumePdfRenderer.cs
  JobFinder.API/Controllers/AiControllers.cs
frontend/src/pages/                  TailoredPage, TailoredDetailPage, AssistantPage
```

## Database changes

None. `CustomizedResumes` and `AIConversationHistory` exist since Phase 1.

## API endpoints

| Method | URL | Purpose |
|---|---|---|
| GET, POST | `/api/tailored-resumes` | List, create (`jobId`, or `jobTitle`, `companyName`, `jobDescription`) |
| GET, DELETE | `/api/tailored-resumes/{id}` | Details, delete |
| POST | `/api/tailored-resumes/{id}/answers` | Answer the questions and regenerate |
| POST | `/api/tailored-resumes/{id}/confirm` | Declare everything true |
| GET | `/api/tailored-resumes/{id}/pdf` | Download; refused before confirmation |
| GET, POST | `/api/assistant/conversations` | List, send a message |
| GET | `/api/assistant/conversations/{id}` | One conversation |

Tailoring and the assistant need a Gemini key (see [Phase 2](phase-2.md#turn-on-the-ai)). Matching does not.

## Test it yourself

| Step | Expected result |
|---|---|
| Open a job | Match percentage, reasons, matched and missing skills |
| Choose **Tailor my resume** without a key | A message says that AI is not set up |
| The same with a key | Comparison page; the PDF unlocks after confirmation |
