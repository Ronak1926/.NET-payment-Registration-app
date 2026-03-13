import { Component, OnInit } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { PaymentDetail } from '../shared/payment-detail.model';
import { PaymentDetailService } from '../shared/payment-detail.service';

@Component({
  selector: 'app-payment-details',
  standalone: false,
  templateUrl: './payment-details.component.html',
  styles: [
  ]
})
export class PaymentDetailsComponent implements OnInit {

  mode: 'details' | 'pay' = 'details';
  selectedForPayment: PaymentDetail | null = null;
  confirmCardNumber = '';
  amount: number | null = null;
  paymentError = '';
  isPaying = false;

  constructor(public service: PaymentDetailService, private toastr: ToastrService) {
  }

  ngOnInit(): void {
    this.service.refreshList();
  }

  populateForm(selectedRecord: PaymentDetail) {
    this.service.formData = Object.assign({}, selectedRecord);
  }

  startPayment(pd: PaymentDetail) {
    this.mode = 'pay';
    this.selectedForPayment = pd;
    this.confirmCardNumber = pd.cardNumber;
    this.amount = null;
    this.paymentError = '';
  }

  backToDetails() {
    this.mode = 'details';
    this.selectedForPayment = null;
    this.confirmCardNumber = '';
    this.amount = null;
    this.paymentError = '';
  }

  submitPayment() {
    if (!this.selectedForPayment) {
      return;
    }

    this.paymentError = '';
    const enteredCard = (this.confirmCardNumber || '').trim();
    const actualCard = (this.selectedForPayment.cardNumber || '').trim();
    if (!enteredCard || enteredCard !== actualCard) {
      this.paymentError = 'Card number does not match.';
      return;
    }

    const amt = Number(this.amount);
    if (!isFinite(amt) || amt <= 0) {
      this.paymentError = 'Amount must be greater than 0.';
      return;
    }

    if (amt > (this.selectedForPayment.balance || 0)) {
      this.paymentError = 'Insufficient balance.';
      return;
    }

    this.isPaying = true;
    this.service
      .makePayment(this.selectedForPayment.paymentDetailId, enteredCard, amt)
      .subscribe({
        next: (res) => {
          this.isPaying = false;
          this.service.list = res as PaymentDetail[];
          const updated = this.service.list.find(
            x => x.paymentDetailId === this.selectedForPayment?.paymentDetailId
          );
          if (updated) {
            this.selectedForPayment = updated;
          }
          this.toastr.success('Payment successful');
          this.backToDetails();
        },
        error: (err) => {
          this.isPaying = false;
          this.paymentError = err?.error || 'Payment failed';
        }
      });
  }

  onDelete(id: number) {
    if (confirm('Are you sure to delete this record?'))
      this.service.deletePaymentDetail(id)
        .subscribe({
          next: res => {
            this.service.list = res as PaymentDetail[]
            this.toastr.error('Deleted successfully', 'Payment Detail Register')
          },
          error: err => { console.log(err) }
        })
  }

}
