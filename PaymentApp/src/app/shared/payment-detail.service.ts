import { Injectable } from '@angular/core';
import { HttpClient } from "@angular/common/http";
import { environment } from 'src/environments/environment';
import { PaymentDetail } from './payment-detail.model';
import { NgForm } from "@angular/forms";

@Injectable({
  providedIn: 'root'
})
export class PaymentDetailService {

  url: string = environment.apiBaseUrl + '/PaymentDetail'
  list: PaymentDetail[] = [];
  deletedList: PaymentDetail[] = [];
  formData: PaymentDetail = new PaymentDetail()
  formSubmitted: boolean = false;
  constructor(private http: HttpClient) { }

  refreshList() {
    this.http.get(this.url)
      .subscribe({
        next: res => {
          this.list = res as PaymentDetail[]
        },
        error: err => { console.log(err) }
      })
  }

  postPaymentDetail() {
    return this.http.post(this.url, this.formData)
  }

  putPaymentDetail() {
    return this.http.put(this.url + '/' + this.formData.paymentDetailId, this.formData)
  }


  deletePaymentDetail(id: number) {
    return this.http.delete(this.url + '/' + id)
  }

  refreshDeletedList(done?: () => void) {
    this.http.get(this.url + '/deleted')
      .subscribe({
        next: res => {
          this.deletedList = res as PaymentDetail[]
          done?.()
        },
        error: err => {
          console.log(err)
          done?.()
        }
      })
  }

  restorePaymentDetail(id: number) {
    return this.http.post(this.url + '/' + id + '/restore', {})
  }

  hardDeletePaymentDetail(id: number) {
    return this.http.delete(this.url + '/' + id + '/hard')
  }

  makePayment(id: number, cardNumber: string, amount: number) {
    return this.http.post(this.url + '/' + id + '/pay', { cardNumber, amount })
  }


  resetForm(form: NgForm) {
    form.form.reset()
    this.formData = new PaymentDetail()
    this.formSubmitted = false
  }
}
