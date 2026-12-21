# Development Workflow

## Purpose

This document describes the standard development workflow for Nordic Solutions.

The workflow follows GitHub's native functionality to minimize complexity, custom automation and maintenance requirements.

## Development Lifecycle

1. Create an issue in GitHub.
2. Refine and prioritize the issue.
3. Assign the issue and move it to Ready.
4. Create a feature branch.
5. Implement the changes.
6. Create a pull request, add it to GitHub Projects and link
   it to the issue using an automatic closing reference.
7. Perform code review and address any requested changes.
8. Verify that all required CI and security checks have passed.
9. Complete all required testing and acceptance criteria.
10. Merge the pull request into the main branch.

Merging a linked pull request into the default branch automatically closes the associated issue.

GitHub Projects automation moves both the merged pull request and the closed issue to Done.

## Project Workflow Automation

| Event | Affected item | Target status |
|---|---|---|
| Item added to project | Issue or pull request | Backlog |
| Pull request linked to issue | Issue | In Progress |
| Code changes requested | Pull request | In Progress |
| Code review approved | Pull request | Testing |
| Pull request merged | Pull request | Done |
| Issue closed | Issue | Done |
| Item reopened | Issue or pull request | Backlog |

Issues are also automatically closed when their project status is changed to Done.

## Definition of Done

Before merging a pull request:

- All acceptance criteria applicable before merging are fulfilled.
- Required CI checks have passed.
- Required security checks have passed.
- Code review is completed and approved.
- Requested changes have been addressed.
- Required testing is completed.

After merging:

- Changes are integrated into the main branch.
- The linked issue is closed.
- The issue and pull request have project status Done.
- Any merge-related acceptance criteria are verified.

## Post-Merge Activities

Additional activities required after merging are tracked separately when applicable.

These may include:

- Deployment.
- Release management.
- Production verification.
- User acceptance testing.
- Operational readiness.

## Security and Governance

Project workflow automation supports the development process but does not enforce security requirements.

Mandatory approvals, required status checks and merge restrictions must be enforced through appropriate repository rulesets.

## Architecture Decision

The GitHub Native Workflow was adopted to reduce complexity and align the development lifecycle with GitHub's built-in functionality.

See issue #17 for the architecture decision and supporting rationale.
