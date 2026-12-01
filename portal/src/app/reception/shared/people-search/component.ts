import {
  Component,
  EventEmitter,
  Input,
  OnDestroy,
  OnInit,
  Output,
  Pipe,
  PipeTransform,
} from '@angular/core';
import { RouterLink } from '@angular/router';
import { SpinnerComponent } from '../../../shared/spinner/component';
import { AsyncPipe, CurrencyPipe, DatePipe } from '@angular/common';
import { Store } from '@ngrx/store';
import {
  debounceTime,
  distinctUntilChanged,
  Observable,
  Subject,
  Subscription,
} from 'rxjs';
import {
  Person,
  SearchPeopleResults,
  SearchPeopleResultEntity,
  Wrapper,
  isRescuer,
  RecentPeopleResults,
} from '../../state';
import {
  selectReceptionRecentPeopleResults,
  selectReceptionSearchPeopleResults,
} from '../../selectors';
import { getMostRecentPeople, searchPeople } from '../../actions';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

@Pipe({
  name: 'highlight',
  standalone: true,
})
export class HighlightPipe implements PipeTransform {
  transform(value: string, search: string | null | undefined): string {
    if (!value || !search) return value || '';

    const escapedSearch = search.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');

    const regex = new RegExp(`(${escapedSearch})`, 'gi');

    return value.replace(regex, '<mark>$1</mark>');
  }
}

@Pipe({
  name: 'personAddress',
  standalone: true,
})
export class PersonAddressPipe implements PipeTransform {
  transform(person: Person) {
    const address = person.address?.find((x) => x.is_primary);
    if (!address) return '';
    return [
      address.address_line_one,
      address.address_line_two,
      address.address_line_three,
      address.city,
      address.region,
      address.postal_code,
    ]
      .filter((x) => !!x)
      .join(', ');
  }
}

@Pipe({
  name: 'personEmail',
  standalone: true,
})
export class PersonEmailPipe implements PipeTransform {
  transform(person: Person) {
    const email = person.emails?.find((x) => x.is_primary);
    if (!email) return '';
    return email.email;
  }
}

@Pipe({
  name: 'personNumber',
  standalone: true,
})
export class PersonNumberPipe implements PipeTransform {
  transform(person: Person) {
    const number = person.phone_numbers?.find((x) => x.is_primary);
    if (!number) return '';
    return number.number;
  }
}

@Component({
  selector: 'people-search',
  templateUrl: './component.html',
  styleUrls: ['./component.scss'],
  standalone: true,
  imports: [
    AsyncPipe,
    DatePipe,
    CurrencyPipe,
    FormsModule,
    ReactiveFormsModule,
    SpinnerComponent,
    HighlightPipe,
    PersonAddressPipe,
    PersonEmailPipe,
    PersonNumberPipe,
  ],
})
export class PeopleSearchComponent implements OnInit, OnDestroy {
  searchResultTerm = '';
  selectedPerson: SearchPeopleResultEntity | null = null;

  search = '';
  private searchSubject = new Subject<string>();

  searchPeopleResults$: Observable<Wrapper<SearchPeopleResults>>;
  recentPeopleResults$: Observable<Wrapper<RecentPeopleResults>>;

  searchSubscription: Subscription | null = null;

  @Input() showRecent: boolean = false;

  @Output() onSelectPerson = new EventEmitter<SearchPeopleResultEntity>();

  isRescuer = isRescuer;

  constructor(private store: Store) {
    this.searchPeopleResults$ = store.select(
      selectReceptionSearchPeopleResults,
    );
    this.recentPeopleResults$ = store.select(
      selectReceptionRecentPeopleResults,
    );
  }

  ngOnInit() {
    this.store.dispatch(searchPeople({ text: '' }));
    if (this.showRecent) {
      this.store.dispatch(getMostRecentPeople());
    }
    this.searchSubscription = this.searchSubject
      .pipe(debounceTime(1000), distinctUntilChanged())
      .subscribe((search) => {
        this.searchResultTerm = search;
        this.store.dispatch(searchPeople({ text: search }));
      });
  }

  ngOnDestroy() {
    this.searchSubscription?.unsubscribe();
  }

  selectPerson(person: SearchPeopleResultEntity) {
    this.selectedPerson = person;
    this.onSelectPerson.emit(person);
  }

  onSearchChange(search: string): void {
    this.searchSubject.next(search || '');
  }
}
