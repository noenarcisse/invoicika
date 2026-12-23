import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { AbstractControl, FormControl, FormGroup, NonNullableFormBuilder, ValidatorFn, Validators } from '@angular/forms';
import { CustomerService } from 'src/app/services/customer.service';
import { NzMessageService } from 'ng-zorro-antd/message';

const EMAIL_REGEX = /^(?=.{1,254}$)(?=.{1,64}@)[a-zA-Z0-9!#$%&'*+\/=?^_`{|}~-]+(?:\.[a-zA-Z0-9!#$%&'*+\/=?^_`{|}~-]+)*@[\p{L}\p{N}](?:[\p{L}\p{N}-]{0,61}[\p{L}\p{N}])?(?:\.[\p{L}\p{N}](?:[\p{L}\p{N}-]{0,61}[\p{L}\p{N}])?)+$/u;

const customerEmailValidator: ValidatorFn = (control: AbstractControl) => {
  const value = control.value;
  if (!value) {
    return null;
  }
  return typeof value === 'string' && EMAIL_REGEX.test(value) ? null : { email: true };
};

@Component({
  selector: 'app-customer-edit',
  templateUrl: './customer-edit.component.html',
  styleUrls: ['./customer-edit.component.less']
})
export class CustomerEditComponent implements OnInit {
  editCustomerForm: FormGroup;
  customerId!: string;
  loading = true;

  constructor(
    private fb: NonNullableFormBuilder,
    private customerService: CustomerService,
    private router: Router,
    private route: ActivatedRoute,
    private message: NzMessageService
  ) {
    this.editCustomerForm = this.fb.group({
      name: new FormControl<string | null>(null, [Validators.required]),
      address: new FormControl<string | null>(null, [Validators.required]),
      phoneNumber: new FormControl<string | null>(null),
      email: new FormControl<string | null>(null, [Validators.required, customerEmailValidator])
    });
  }

  ngOnInit(): void {
    this.customerId = this.route.snapshot.paramMap.get('customerId')!;
    this.customerService.getCustomerById(this.customerId).subscribe((customer) => {
      this.editCustomerForm.patchValue({
        name: customer.name,
        address: customer.address,
        phoneNumber: customer.phoneNumber,
        email: customer.email
      });
      this.loading = false;
    }, error => {
      this.message.error('Error loading customer details');
      this.loading = false;
    });
  }

  submitForm(): void {
    if (this.editCustomerForm.valid) {
      this.loading = true;
      const updatedCustomer = {
        customerId: this.customerId,
        ...this.editCustomerForm.value
      };

      this.customerService.updateCustomer(this.customerId, updatedCustomer).subscribe({
        next: () => {
          this.loading = false;
          this.message.success('Customer updated successfully');
          this.router.navigate(['/customers/all']);
        },
        error: (err) => {
          this.loading = false;
          this.message.error('Error updating customer');
          console.error('Error updating customer:', err);
        }
      });
    }
  }

  resetForm(e: MouseEvent): void {
    e.preventDefault();
    this.editCustomerForm.reset();
  }

  onBack(): void {
    this.router.navigate(['/customers/all']);
  }
}
