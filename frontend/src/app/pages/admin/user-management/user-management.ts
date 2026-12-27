import { Component, inject, signal, OnInit, DestroyRef } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatSortModule } from '@angular/material/sort';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatCardModule } from '@angular/material/card';
import { MatDividerModule } from '@angular/material/divider';
import { TranslocoModule, TranslocoService } from '@jsverse/transloco';
import { Admin, UserListItem } from '../../../services/admin';
import { Roles } from '../../../services/role-management';
import { debounceTime, distinctUntilChanged, Subject } from 'rxjs';
import { LatestRequest } from '../../../shared/latest-request';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { PersonItem } from '../person-management/person-management';
import { ColumnReorder } from '../../../components/column-reorder/column-reorder';
import { DataTableController } from '../../../shared/data-table-controller';
import { MatDialog } from '@angular/material/dialog';
import { RoleHistoryDialog } from '../../../components/role-history-dialog/role-history-dialog';

@Component({
  selector: 'app-user-management',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatTableModule,
    MatPaginatorModule,
    MatSortModule,
    MatButtonModule,
    MatIconModule,
    MatChipsModule,
    MatTooltipModule,
    MatSelectModule,
    MatFormFieldModule,
    MatInputModule,
    MatCardModule,
    MatDividerModule,
    TranslocoModule,
    ColumnReorder
  ],
  templateUrl: './user-management.html',
  styleUrl: './user-management.scss',
})
export class UserManagement implements OnInit {
  private adminService = inject(Admin);
  private rolesService = inject(Roles);
  private fb = inject(FormBuilder);
  private destroyRef = inject(DestroyRef);
  private listRequest = new LatestRequest();
  private personSearchRequest = new LatestRequest();
  private transloco = inject(TranslocoService);
  private http = inject(HttpClient);
  private dialog = inject(MatDialog);
  private router = inject(Router);

  users = signal<UserListItem[]>([]);
  totalCount = signal(0);

  table = new DataTableController<UserListItem>({
    tableKey: 'users',
    defaultSort: { active: 'userName', direction: 'asc' },
    onChange: () => this.loadUsers(),
    columns: [
      { key: 'userName', header: () => this.transloco.translate('admin.users.name'), sortable: true, exportValue: (u) => u.userName },
      { key: 'email', header: () => this.transloco.translate('admin.users.email'), sortable: true, exportValue: (u) => u.email },
      { key: 'roles', header: () => this.transloco.translate('admin.users.roles'), exportValue: (u) => u.roles.join('; ') },
      {
        key: 'status',
        header: () => this.transloco.translate('admin.users.status'),
        exportValue: (u) => u.isActive
          ? this.transloco.translate('admin.users.activeOnly')
          : this.transloco.translate('admin.users.inactiveOnly'),
      },
      {
        key: 'personLinked',
        header: () => this.transloco.translate('admin.users.personLinked'),
        exportValue: (u) => u.personId
          ? this.transloco.translate('admin.users.linked')
          : this.transloco.translate('admin.users.notLinked'),
      },
      { key: 'createdAt', header: () => this.transloco.translate('admin.users.createdAt'), sortable: true, exportValue: (u) => u.createdAt },
    ],
  });

  availableRoles = signal<string[]>([]);

  searchControl = this.fb.control('');
  roleFilterControl = this.fb.control('');
  statusFilterControl = this.fb.control<boolean | null>(null);

  private searchSubject = new Subject<string>();

  showCreateForm = signal(false);
  createdUserPassword = signal<string | null>(null);
  errorMessage = signal<string | null>(null);

  showPersonSearch = signal(false);
  linkingUserId = signal<string | null>(null);
  persons = signal<PersonItem[]>([]);
  personSearch = this.fb.control('');
  private personSearchSubject = new Subject<string>();

  createForm = this.fb.group({
    userName: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    password: [''],
    role: ['', Validators.required]
  });

  ngOnInit(): void {
    this.table.restore();

    this.searchSubject.pipe(debounceTime(400), distinctUntilChanged(), takeUntilDestroyed(this.destroyRef)).subscribe(() => {
      this.table.pageIndex = 0;
      this.loadUsers();
    });

    this.searchControl.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(val => this.searchSubject.next(val || ''));
    this.roleFilterControl.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => {
      this.table.pageIndex = 0;
      this.loadUsers();
    });
    this.statusFilterControl.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => {
      this.table.pageIndex = 0;
      this.loadUsers();
    });

    this.loadUsers();
    this.loadAvailableRoles();

    this.personSearchSubject.pipe(debounceTime(400), distinctUntilChanged(), takeUntilDestroyed(this.destroyRef)).subscribe(() => {
      this.searchPersons();
    });
    this.personSearch.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(val =>
      this.personSearchSubject.next(val || ''));
  }

  exportUsers(): void {
    this.table.exportRows('users.csv', this.users());
  }

  loadUsers(): void {
    this.listRequest.run(this.adminService.getUsers({
      page: this.table.page,
      pageSize: this.table.pageSize,
      sortBy: this.table.sortActive,
      sortDirection: this.table.sortDirection || 'asc',
      search: this.searchControl.value || undefined,
      roleFilter: this.roleFilterControl.value || undefined,
      statusFilter: this.statusFilterControl.value ?? undefined
    }), {
      next: (data) => {
        this.users.set(data.items);
        this.totalCount.set(data.totalCount);
      },
      error: (err) => this.errorMessage.set(err.error || this.transloco.translate('common.loadError'))
    });
  }

  loadAvailableRoles(): void {
    this.rolesService.getRoles().subscribe({
      next: (data) => this.availableRoles.set(data.map(r => r.name)),
      error: (err) => this.errorMessage.set(err.error || this.transloco.translate('common.loadError'))
    });
  }

  toggleCreateForm(): void {
    this.showCreateForm.set(!this.showCreateForm());
    this.createdUserPassword.set(null);
    this.createForm.reset({ role: '' });
  }

  createUser(): void {
    if (this.createForm.invalid) return;

    const { userName, email, password, role } = this.createForm.value;

    this.adminService.createUser({
      userName: userName!,
      email: email!,
      role: role!,
      password: password || undefined
    }).subscribe({
      next: (res) => {
        this.createdUserPassword.set(res.temporaryPassword);
        this.loadUsers();
        this.createForm.reset({ role: '' });
      },
      error: (err) => this.errorMessage.set(err.error || this.transloco.translate('common.saveError'))
    });
  }

  // All role editing — add, remove, and setting a start/expiry window — happens on the dedicated
  // per-user page. This keeps one code path for the user_roles audit trail instead of a
  // dateless quick-add here plus a dated editor there.
  manageRoles(user: UserListItem): void {
    this.router.navigate(['/admin/users', user.id, 'roles']);
  }

  toggleActive(user: UserListItem): void {
    const action = user.isActive
      ? this.adminService.deactivateUser(user.id)
      : this.adminService.activateUser(user.id);

    action.subscribe({
      next: () => this.loadUsers(),
      error: (err) => this.errorMessage.set(err.error || this.transloco.translate('common.saveError'))
    });
  }

  resetPassword(userId: string): void {
    this.adminService.resetPassword(userId).subscribe({
      next: (res) => {
        this.createdUserPassword.set(res.temporaryPassword);
        this.loadUsers();
      },
      error: (err) => this.errorMessage.set(err.error || this.transloco.translate('common.saveError'))
    });
  }

  deleteUser(userId: string): void {
    if (!confirm(this.transloco.translate('admin.users.confirmDelete'))) return;
    this.adminService.deleteUser(userId).subscribe({
      next: () => this.loadUsers(),
      error: (err) => this.errorMessage.set(err.error || this.transloco.translate('common.deleteError'))
    });
  }

  openPersonSearch(userId: string): void {
    this.linkingUserId.set(userId);
    this.showPersonSearch.set(true);
    this.searchPersons();
  }

  searchPersons(): void {
    let params = new HttpParams()
      .set('page', 1)
      .set('pageSize', 10);
    if (this.personSearch.value)
      params = params.set('search', this.personSearch.value);

    this.personSearchRequest.run(this.http.get<any>(`${environment.apiUrl}/person`, { params }), {
      next: (data) => this.persons.set(data.items)
    });
  }

  linkPerson(personId: number): void {
    const userId = this.linkingUserId();
    if (!userId) return;

    this.adminService.linkPerson(userId, personId).subscribe({
      next: () => {
        this.showPersonSearch.set(false);
        this.linkingUserId.set(null);
        this.loadUsers();
      },
      error: (err) => this.errorMessage.set(err.error || this.transloco.translate('common.saveError'))
    });
  }

  unlinkPerson(userId: string): void {
    this.adminService.unlinkPerson(userId).subscribe({
      next: () => this.loadUsers(),
      error: (err) => this.errorMessage.set(err.error || this.transloco.translate('common.saveError'))
    });
  }

  openRoleHistory(user: UserListItem): void {
    this.adminService.getRoleHistory(user.id).subscribe({
      next: (history) => {
        this.dialog.open(RoleHistoryDialog, {
          data: { userName: user.userName, history },
          width: '600px'
        });
      },
      error: (err) => this.errorMessage.set(err.error || this.transloco.translate('common.loadError'))
    });
  }
}
