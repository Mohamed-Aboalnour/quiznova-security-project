# QuizNova — Security Project Submission

This repository groups the QuizNova API, web client, security assessment notes, and evidence for a local educational security project.

## Project map

| Folder | Contents |
|---|---|
| [`quiznova-api/`](quiznova-api/README.md) | ASP.NET Core API, domain/application layers, tests, and infrastructure configuration. |
| [`quiznova-web/`](quiznova-web/README.md) | Angular web client, end-to-end test sources, and frontend infrastructure configuration. |
| [`Documentation/`](Documentation/01-security-assessment.md) | Arabic assessment record, findings, fixes, and limitations. |
| [`Before/`](Before/README.md) | Baseline ZAP reports and evidence from before the authorization fixes. |
| [`After/`](After/README.md) | Post-fix passive ZAP reports and evidence. |
| [`Pictures_for_Wep/`](Pictures_for_Wep/) | Project screenshots collected during the work. |
| [`CybersecurityBasics_Project_Description-2.pdf`](CybersecurityBasics_Project_Description-2.pdf) | Assignment brief supplied with the project. |

## Security work recorded

- Added server-side ownership checks for student enrollment endpoints. The recorded ZAP evidence shows the student's own request returning `200 OK` and a request for another student's ID returning `403 Forbidden`.
- Added student/instructor scope checks to quiz-attempt paths and removed shared output caching from personal attempt responses. The recorded other-student list request returns `403 Forbidden`; the earlier response was `200 OK` with an empty list, so no quiz-attempt records were exposed in that observation.
- Ran a limited SQLMap check against the local login email field. SQLMap did not identify an injectable parameter in that run; this is not proof that every application input is free from SQL injection.
- Saved a ZAP baseline and separate post-fix passive reports. The post-fix reports cover normal browsing only and are not a like-for-like comparison with the earlier active API scan. Remaining header and frontend resource findings are listed in the assessment document.

## Run the applications

Use the setup instructions in each project README:

- [API setup](quiznova-api/README.md)
- [Web setup](quiznova-web/README.md)

The saved security evidence is from the local development environment. It is not a production security certification. Do not reuse development configuration values in a deployed environment.

## Source and attribution

The API and web projects originated from the QuizNova repositories in the [`quiz-nova` GitHub organization](https://github.com/quiz-nova). Their original README and license files are retained in each project folder. Security-assessment changes and evidence are documented in this submission. This consolidated submission is hosted at [Mohamed-Aboalnour/quiznova-security-project](https://github.com/Mohamed-Aboalnour/quiznova-security-project).

## Assessment links

The security assessment and ZAP evidence are in [`Documentation/`](Documentation/01-security-assessment.md), [`Before/`](Before/README.md), and [`After/`](After/README.md). The shared [Google Drive evidence folder](https://drive.google.com/drive/folders/1S9aelaAfbJb3krQmC5UuFQjGWlffYNo0?usp=sharing) contains the Before and After screenshots and the security assessment file.
