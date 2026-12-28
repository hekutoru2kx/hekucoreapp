import { ComponentFixture, TestBed } from '@angular/core/testing';

import { NavBar } from './nav-bar';
import { provideTestApp } from '../../testing/test-providers';

describe('NavBar', () => {
  let component: NavBar;
  let fixture: ComponentFixture<NavBar>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [NavBar],
      providers: provideTestApp(),
    }).compileComponents();

    fixture = TestBed.createComponent(NavBar);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  // Real links, so right-click, middle-click and Ctrl+click can open a new tab.
  it('should render navigation as links with an address', () => {
    const hrefs = Array.from(fixture.nativeElement.querySelectorAll('a[href]') as NodeListOf<HTMLAnchorElement>)
      .map((a) => a.getAttribute('href'));
    expect(hrefs).toEqual(expect.arrayContaining(['/', '/login', '/register']));
  });
});
