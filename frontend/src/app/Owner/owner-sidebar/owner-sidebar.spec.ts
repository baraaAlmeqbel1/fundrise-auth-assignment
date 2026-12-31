import { ComponentFixture, TestBed } from '@angular/core/testing';
import { OwnerSidebar } from './owner-sidebar';

describe('OwnerSidebar', () => {
  let component: OwnerSidebar;
  let fixture: ComponentFixture<OwnerSidebar>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OwnerSidebar],
    }).compileComponents();

    fixture = TestBed.createComponent(OwnerSidebar);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
