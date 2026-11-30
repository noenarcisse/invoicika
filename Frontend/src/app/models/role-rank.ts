export enum RoleRank {
  Unactive = 0,
  Employee = 1,
  Admin = 2,
}

export const ROLE_RANK_LABELS: Record<RoleRank, string> = {
  [RoleRank.Unactive]: 'Unactive',
  [RoleRank.Employee]: 'Employee',
  [RoleRank.Admin]: 'Admin',
};

export const ROLE_RANK_OPTIONS = Object.values(RoleRank)
  .filter((v) => typeof v === 'number')
  .map((value) => ({ value: value as RoleRank, label: ROLE_RANK_LABELS[value as RoleRank] }));
