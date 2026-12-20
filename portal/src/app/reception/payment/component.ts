import {
  Component,
  OnDestroy,
  OnInit,
  Pipe,
  PipeTransform,
} from '@angular/core';
import { RouterLink } from '@angular/router';
import { SpinnerComponent } from '../../shared/spinner/component';
import {
  AsyncPipe,
  CurrencyPipe,
  DatePipe,
  KeyValuePipe,
} from '@angular/common';
import { Store } from '@ngrx/store';
import { Observable, Subscription, timer } from 'rxjs';
import {
  FirstTimeReceptionPayment,
  FirstTimeReceptionPayments,
  MerchandiseCategory,
  MerchandiseItem,
  SearchPeopleResultEntity,
  TakePaymentCommand,
  Wrapper,
} from '../state';
import {
  selectReceptionDashboard,
  selectReceptionFirstTimePayments,
  selectReceptionMerchandise,
  selectReceptionPayment,
} from '../selectors';
import {
  getFirstTimeReceptionPayments,
  getMerchandise,
  getReceptionDashboard,
  takePayment,
} from '../actions';
import {
  PeopleSearchComponent,
  PersonAddressPipe,
  PersonEmailPipe,
  PersonNumberPipe,
} from '../shared/people-search/component';

type SelectedMerchandise = {
  [id: number]: { item: MerchandiseItem; quantity: number };
};

type AddedPayment = {
  type: 'Card' | 'Cash' | '';
  amount: number | null;
  txn: number | null;
};

type AddedPayments = {
  [index: number]: AddedPayment;
};

const calculateMerchandiseTotal = (value: SelectedMerchandise) => {
  return Object.keys(value)
    .map((key) => value[Number(key)])
    .map((a) => a.item.price * a.quantity)
    .reduce((a, b) => a + b, 0);
};

@Pipe({
  name: 'paymentTotal',
  standalone: true,
})
export class PaymentTotalPipe implements PipeTransform {
  transform(value: AddedPayments) {
    return Object.keys(value)
      .map((key) => value[Number(key)])
      .map((a) => a.amount || 0)
      .reduce((a, b) => a + b, 0);
  }
}

@Pipe({
  name: 'merchTotal',
  standalone: true,
})
export class MerchTotalPipe implements PipeTransform {
  transform(value: SelectedMerchandise) {
    return calculateMerchandiseTotal(value);
  }
}

@Component({
  selector: 'reception-payment',
  standalone: true,
  templateUrl: './component.html',
  styleUrls: ['./component.scss'],
  imports: [
    AsyncPipe,
    CurrencyPipe,
    KeyValuePipe,
    SpinnerComponent,
    PeopleSearchComponent,
    MerchTotalPipe,
    PaymentTotalPipe,
    PersonAddressPipe,
    PersonNumberPipe,
    PersonEmailPipe,
  ],
})
export class ReceptionPaymentComponent implements OnInit, OnDestroy {
  merchandisePurchased: 'Y' | 'N' | null = null;

  hasVisitedBefore: 'Y' | 'N' | null = 'Y';
  selectedPerson: SearchPeopleResultEntity | null = null;
  selectedMerchandise: SelectedMerchandise = {};
  addedPayments: AddedPayments = {};
  firstTimePayment: number | null = null;

  hoveredCategory: MerchandiseCategory | null = null;

  payment$: Observable<Wrapper<TakePaymentCommand>>;
  merchandise$: Observable<Wrapper<MerchandiseCategory[]>>;
  firstTimePayments$: Observable<Wrapper<FirstTimeReceptionPayments>>;

  firstTimeSubscription: Subscription | null = null;

  showPerson = true;
  showMerchandise = false;
  showPayments = false;

  constructor(private store: Store) {
    this.payment$ = this.store.select(selectReceptionPayment);
    this.merchandise$ = this.store.select(selectReceptionMerchandise);
    this.firstTimePayments$ = this.store.select(
      selectReceptionFirstTimePayments,
    );
  }

  ngOnInit() {
    this.store.dispatch(getMerchandise());
    this.firstTimeSubscription = timer(0, 10_000).subscribe((_) => {
      this.store.dispatch(getFirstTimeReceptionPayments());
    });
    this.addPayment();
  }

  ngOnDestroy() {
    this.firstTimeSubscription?.unsubscribe();
  }

  selectPerson(person: SearchPeopleResultEntity) {
    this.firstTimePayment = null;
    this.selectedPerson = person;
  }

  selectFirstTimePayment(payment: FirstTimeReceptionPayment) {
    this.firstTimePayment = payment.entity.id;
    this.selectedPerson = payment.references[0].entity;
  }

  minusOneMerch(item: MerchandiseItem) {
    const quantity = this.selectedMerchandise[item.id].quantity;
    if (quantity <= 1) {
      const copy = { ...this.selectedMerchandise };
      delete copy[item.id];
      this.selectedMerchandise = copy;
    } else {
      this.selectedMerchandise = {
        ...this.selectedMerchandise,
        [item.id]: {
          item,
          quantity: quantity - 1,
        },
      };
    }
  }

  addOneMerch(item: MerchandiseItem) {
    const quantity = this.selectedMerchandise[item.id].quantity;
    this.selectedMerchandise = {
      ...this.selectedMerchandise,
      [item.id]: {
        item,
        quantity: quantity + 1,
      },
    };
  }

  setOneMerch(item: MerchandiseItem) {
    this.selectedMerchandise = {
      ...this.selectedMerchandise,
      [item.id]: { item, quantity: 1 },
    };
  }

  setPaymentType(index: number, type: 'Card' | 'Cash') {
    this.addedPayments = {
      ...this.addedPayments,
      [index]: {
        ...this.addedPayments[index],
        type,
      },
    };
  }

  setPaymentAmount(index: number, amount: number) {
    this.addedPayments = {
      ...this.addedPayments,
      [index]: {
        ...this.addedPayments[index],
        amount,
      },
    };
  }

  setPaymentReceipt(index: number, txn: number) {
    this.addedPayments = {
      ...this.addedPayments,
      [index]: {
        ...this.addedPayments[index],
        txn,
      },
    };
  }

  addPayment() {
    this.addedPayments = {
      ...this.addedPayments,
      [Object.keys(this.addedPayments).length]: {
        type: '',
        amount: null,
        txn: null,
      },
    };
  }

  removePayment(index: number) {
    const copy = { ...this.addedPayments };
    delete copy[index];
    this.addedPayments = copy;
  }

  isValid(payments: AddedPayments) {
    for (const key of Object.keys(payments)) {
      const payment = payments[Number(key)];
      if (!payment.type) return false;
      if (!payment.amount) return false;
      if (payment.amount <= 0) return false;
      if (payment.type === 'Card') {
        if (!payment.txn) return false;
        if (payment.txn < 1000 || payment.txn > 9999) return false;
      }
    }
    return true;
  }

  takePayment() {
    this.store.dispatch(
      takePayment({
        payment: {
          hasVisitedBefore: this.hasVisitedBefore === 'Y',
          firstTimePaymentId:
            this.hasVisitedBefore === 'Y' ? this.firstTimePayment : null,
          personId: this.selectedPerson?.id!,
          merchandise: Object.keys(this.selectedMerchandise)
            .map((key) => this.selectedMerchandise[Number(key)])
            .filter((item) => item.quantity > 0)
            .map((item) => ({ id: item.item.id, quantity: item.quantity })),
          payments: Object.keys(this.addedPayments)
            .map((key) => this.addedPayments[Number(key)])
            .filter((payment) => (payment.amount || 0) > 0)
            .map((payment) => ({
              paymentMethod: payment.type === 'Card' ? 'Card' : 'Cash',
              value: payment.amount || 0,
              receiptNumber: payment.txn,
            })),
        },
      }),
    );
  }
}
