import { Component, inject, Input } from '@angular/core';
import { ConfirmationToken } from '@stripe/stripe-js';
import { CartService } from '../../../core/services/cart.service';
import { CurrencyPipe } from '@angular/common';
import { AddressPipe } from "../../../shared/pipes/address.pipe";
import { PaymentCardPipe } from '../../../shared/pipes/payment-card.pipe';

@Component({
  selector: 'app-checout-review',
  standalone: true,
  imports: [
    CurrencyPipe,
    AddressPipe, PaymentCardPipe
  ],
  templateUrl: './checout-review.component.html',
  styleUrl: './checout-review.component.scss'
})
export class ChecoutReviewComponent {
  cartService = inject(CartService);
  @Input() confirmationToken?: ConfirmationToken;
}
