# OMNIA Smoke Test Checklist

## Pre-Release Smoke Tests

Run this checklist before every release to ensure core functionality works.

---

## 1. Installation & Startup

- [ ] Application installs without errors
- [ ] Application launches within 3 seconds
- [ ] No crash on startup
- [ ] Main window displays correctly
- [ ] All navigation menu items visible

## 2. Dashboard View

- [ ] Dashboard loads as default view
- [ ] System information displays
- [ ] Quick stats are populated
- [ ] Recently played games section works
- [ ] No layout issues or clipping

## 3. Game Library

- [ ] Games list loads
- [ ] All installed platforms detected
- [ ] Game covers display (if available)
- [ ] Filter by platform works
- [ ] Search functionality works
- [ ] View mode switching works (Grid/List/Grouped)
- [ ] Launch game button functions
- [ ] Favorite toggle works
- [ ] Favorites persist after restart

## 4. Hardware Monitoring

- [ ] CPU information displays
- [ ] CPU usage updates in real-time
- [ ] GPU information displays (if detected)
- [ ] RAM usage displays correctly
- [ ] Storage drives listed
- [ ] Network information shows
- [ ] Temperature readings work (if available)

## 5. Performance View

- [ ] Performance graphs render
- [ ] Real-time updates work
- [ ] No memory leaks after 5 minutes

## 6. Settings

- [ ] Settings page opens
- [ ] Settings can be modified
- [ ] Settings persist after restart
- [ ] Theme changes apply correctly

## 7. Authentication (if enabled)

- [ ] Sign in form displays
- [ ] Email/password validation works
- [ ] Sign in with valid credentials succeeds
- [ ] Sign out works
- [ ] Session persists after restart
- [ ] OAuth (Google) flow works

## 8. PC Organizer

- [ ] View loads without errors
- [ ] File categories display
- [ ] Actions work as expected

## 9. Mod Assistant (if applicable)

- [ ] Mod managers detected
- [ ] Game mod support displays

## 10. Updates

- [ ] Update check works
- [ ] Version information displays

---

## Performance Checks

- [ ] Idle CPU usage < 5%
- [ ] Memory usage < 300 MB (idle)
- [ ] Memory usage < 500 MB (active)
- [ ] UI remains responsive during operations
- [ ] No visible lag during navigation

## Final Checks

- [ ] Application closes cleanly
- [ ] No orphan processes remain
- [ ] Log files created without errors
- [ ] No unhandled exceptions in logs

---

## Test Environment

| Item | Value |
|------|-------|
| OS Version | |
| .NET Version | |
| RAM | |
| GPU | |
| Test Date | |
| Tester | |
| Build Version | |

## Notes

```
Add any notes or issues found during testing here:




```

## Result

- [ ] PASS - Ready for release
- [ ] FAIL - Issues found (list above)
