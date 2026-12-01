import { Component, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { SpinnerComponent } from '../../shared/spinner/component';
import { AsyncPipe, CurrencyPipe, DatePipe } from '@angular/common';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import {
  MerchandiseCategory,
  MerchandiseItem,
  SearchPeopleResultEntity,
  Wrapper,
} from '../state';
import {
  selectReceptionDashboard,
  selectReceptionMerchandise,
} from '../selectors';
import { getMerchandise, getReceptionDashboard } from '../actions';
import { PeopleSearchComponent } from '../shared/people-search/component';

@Component({
  selector: 'reception-payment',
  standalone: true,
  templateUrl: './component.html',
  styleUrls: ['./component.scss'],
  imports: [AsyncPipe, CurrencyPipe, SpinnerComponent, PeopleSearchComponent],
})
export class ReceptionPaymentComponent implements OnInit {
  merchandisePurchased: 'Y' | 'N' | null = null;

  selectedPerson: SearchPeopleResultEntity | null = null;
  selectedMerchandise: {
    [id: number]: { item: MerchandiseItem; quantity: number };
  } = {};

  hoveredCategory: MerchandiseCategory | null = null;

  merchandise$: Observable<Wrapper<MerchandiseCategory[]>>;

  constructor(private store: Store) {
    this.merchandise$ = this.store.select(selectReceptionMerchandise);
  }

  ngOnInit() {
    this.store.dispatch(getMerchandise());
  }

  selectPerson(person: SearchPeopleResultEntity) {
    this.selectedPerson = person;
  }
}
