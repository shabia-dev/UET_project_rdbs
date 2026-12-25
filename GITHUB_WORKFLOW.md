# Suggested GitHub workflow

Use one branch per module and merge through pull requests where possible.

## Suggested ownership
- Project lead (you): project setup, shared layout, database integration, authentication/OTP, final integration.
- Teammate 2: Orders module (review controller, order form, status workflow, tests).
- Teammate 3: Menu and inventory module (validation, admin permissions, test data).
- Teammate 4: Analytics and dashboard (verify calculations against SQL queries, screenshots, documentation).
- Any remaining teammate: reservations and staff-management testing/documentation.

Everyone should understand and be able to explain the code they submit. Do not claim someone authored code they did not write; record AI assistance according to your instructor's policy.

## Suggested commits
1. `chore: create ASP.NET Core MVC project structure`
2. `feat: add SQL Server EF Core data models`
3. `feat: add cookie authentication and role policies`
4. `feat: implement email OTP with three-send and three-attempt limits`
5. `feat: build dashboard with database-backed metrics`
6. `feat: add order creation and status management`
7. `feat: add menu and inventory management`
8. `feat: add analytics and sales queries`
9. `feat: add staff and reservation modules`
10. `style: apply restaurant operations dashboard theme`
11. `docs: add setup guide and SQL demonstration queries`
12. `test: verify core user workflows`

## Basic Git commands
```bash
git status
git add .
git commit -m "chore: create ASP.NET Core MVC project structure"
git push -u origin main
```

For later work, use the relevant feature branch and commit only the files for that module. Never commit SMTP passwords, real admin passwords, database backups containing personal data, or other secrets.
