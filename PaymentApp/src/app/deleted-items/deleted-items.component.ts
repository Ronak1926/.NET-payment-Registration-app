import { Component, OnInit } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { PaymentDetailService } from '../shared/payment-detail.service';
import { PaymentDetail } from '../shared/payment-detail.model';

@Component({
  selector: 'app-deleted-items',
  standalone: false,
  templateUrl: './deleted-items.component.html',
  styles: []
})
export class DeletedItemsComponent implements OnInit {
  isLoading = false;

  constructor(public service: PaymentDetailService, private toastr: ToastrService) {}

  ngOnInit(): void {
    this.refresh();
  }

  refresh() {
    this.isLoading = true;
    this.service.refreshDeletedList(() => {
      this.isLoading = false;
    });
  }

  restore(id: number) {
    this.service.restorePaymentDetail(id).subscribe({
      next: (res: unknown) => {
        this.service.deletedList = res as PaymentDetail[];
        this.toastr.success('Restored successfully');
      },
      error: () => this.toastr.error('Restore failed')
    });
  }

  hardDelete(id: number) {
    if (!confirm('Delete permanently? This cannot be undone.')) return;

    this.service.hardDeletePaymentDetail(id).subscribe({
      next: (res: unknown) => {
        this.service.deletedList = res as PaymentDetail[];
        this.toastr.error('Deleted permanently');
      },
      error: () => this.toastr.error('Delete failed')
    });
  }
}
