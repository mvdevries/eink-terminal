import { SettingsChange } from './settings';

export type SettingsIssue =
  | 'refreshMinInvalid'
  | 'refreshMaxBelowMin'
  | 'retentionInvalid'
  | 'timeZoneMissing';

export function validateSettingsChange(change: SettingsChange): readonly SettingsIssue[] {
  const issues: SettingsIssue[] = [];
  if (!Number.isInteger(change.refreshMinSeconds) || change.refreshMinSeconds <= 0) {
    issues.push('refreshMinInvalid');
  }
  if (!Number.isInteger(change.refreshMaxSeconds) || change.refreshMaxSeconds < change.refreshMinSeconds) {
    issues.push('refreshMaxBelowMin');
  }
  if (!Number.isInteger(change.retentionDays) || change.retentionDays <= 0) {
    issues.push('retentionInvalid');
  }
  if (change.timeZone.trim().length === 0) {
    issues.push('timeZoneMissing');
  }
  return issues;
}
