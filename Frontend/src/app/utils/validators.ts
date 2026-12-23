import { AbstractControl, ValidatorFn } from '@angular/forms';

const EMAIL_REGEX = /^(?=.{1,254}$)(?=.{1,64}@)[a-zA-Z0-9!#$%&'*+\/=?^_`{|}~-]+(?:\.[a-zA-Z0-9!#$%&'*+\/=?^_`{|}~-]+)*@[\p{L}\p{N}](?:[\p{L}\p{N}-]{0,61}[\p{L}\p{N}])?(?:\.[\p{L}\p{N}](?:[\p{L}\p{N}-]{0,61}[\p{L}\p{N}])?)+$/u;

export const customerEmailValidator: ValidatorFn = (control: AbstractControl) => {
  const value = control.value;
  if (!value) {
    return null;
  }
  return typeof value === 'string' && EMAIL_REGEX.test(value) ? null : { email: true };
};
