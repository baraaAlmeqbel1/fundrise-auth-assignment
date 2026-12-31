
import { Injectable } from '@angular/core';
import { Subject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class OwnerNavigationService {
  private readonly sectionSubject = new Subject<string>();

  readonly sectionSelected$ = this.sectionSubject.asObservable();

  navigateTo(section: string): void {
    this.sectionSubject.next(section);
  }
}
