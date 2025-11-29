$file = 'C:\Users\thebr\OneDrive\Desktop\OMNIA\OMNIA\Views\PCOrganizerView.xaml'
$content = Get-Content $file -Raw

# Find the old Desktop Items section
$oldStartMarker = '<!-- Desktop Items Section -->'
$oldEndMarker = '<!-- Startup Programs Section -->'

$startIndex = $content.IndexOf($oldStartMarker)
$endIndex = $content.IndexOf($oldEndMarker)

if ($startIndex -eq -1 -or $endIndex -eq -1) {
    Write-Host "Could not find Desktop Items section markers"
    exit 1
}

# Extract before and after sections
$before = $content.Substring(0, $startIndex)
$after = $content.Substring($endIndex)

# Create the comprehensive new Desktop Items UI
$newSection = @'
<!-- Desktop Items Section with Categorization & Visual Breakdown -->
                <Border Background="{StaticResource SecondaryBrush}" CornerRadius="12" Padding="24" Margin="0,0,0,20"
                        Visibility="{Binding DesktopItems.Count, Mode=OneWay, Converter={StaticResource CountToVisibilityConverter}}">
                    <StackPanel>
                        <!-- Header with Stats -->
                        <Grid Margin="0,0,0,16">
                            <Grid.ColumnDefinitions>
                                <ColumnDefinition Width="*"/>
                                <ColumnDefinition Width="Auto"/>
                                <ColumnDefinition Width="Auto"/>
                            </Grid.ColumnDefinitions>

                            <TextBlock Text="🖥️ Desktop Items" Style="{StaticResource HeadingText}"/>

                            <Border Grid.Column="1" Background="{StaticResource AccentBrush}" CornerRadius="8" Padding="12,6" Margin="0,0,12,0">
                                <TextBlock FontWeight="SemiBold">
                                    <Run Text="{Binding DesktopItems.Count, Mode=OneWay}"/>
                                    <Run Text=" items • "/>
                                    <Run Text="{Binding TotalDesktopSizeFormatted, Mode=OneWay}"/>
                                </TextBlock>
                            </Border>

                            <Button Grid.Column="2" Content="{Binding IsDesktopItemsExpanded, Converter={StaticResource BoolToViewDetailsTextConverter}}"
                                    Command="{Binding ToggleDesktopItemsCommand}"
                                    Style="{StaticResource IconButton}"
                                    Padding="12,6" FontSize="12"/>
                        </Grid>

                        <!-- Visual Breakdown Chart & Categories -->
                        <StackPanel Visibility="{Binding IsDesktopItemsExpanded, Converter={StaticResource BoolToVisibilityConverter}}">

                            <!-- Visual Storage Breakdown Bar -->
                            <Border Background="{StaticResource TertiaryBrush}" CornerRadius="8" Padding="16" Margin="0,0,0,16">
                                <StackPanel>
                                    <TextBlock Text="📊 Category Breakdown" Style="{StaticResource BodyText}" FontWeight="SemiBold" Margin="0,0,0,12"/>

                                    <!-- Horizontal stacked bar chart -->
                                    <Grid Height="40" Margin="0,0,0,12">
                                        <Grid.ColumnDefinitions>
                                            <ColumnDefinition Width="{Binding FoldersPercentage, Converter={StaticResource PercentageToGridLengthConverter}}"/>
                                            <ColumnDefinition Width="{Binding DocumentsPercentage, Converter={StaticResource PercentageToGridLengthConverter}}"/>
                                            <ColumnDefinition Width="{Binding ImagesPercentage, Converter={StaticResource PercentageToGridLengthConverter}}"/>
                                            <ColumnDefinition Width="{Binding ShortcutsPercentage, Converter={StaticResource PercentageToGridLengthConverter}}"/>
                                            <ColumnDefinition Width="{Binding ExecutablesPercentage, Converter={StaticResource PercentageToGridLengthConverter}}"/>
                                            <ColumnDefinition Width="{Binding OtherItemsPercentage, Converter={StaticResource PercentageToGridLengthConverter}}"/>
                                        </Grid.ColumnDefinitions>

                                        <Border Grid.Column="0" Background="#4CAF50" CornerRadius="4,0,0,4" Margin="0,0,1,0"/>
                                        <Border Grid.Column="1" Background="#2196F3" Margin="0,0,1,0"/>
                                        <Border Grid.Column="2" Background="#FF9800" Margin="0,0,1,0"/>
                                        <Border Grid.Column="3" Background="#9C27B0" Margin="0,0,1,0"/>
                                        <Border Grid.Column="4" Background="#F44336" Margin="0,0,1,0"/>
                                        <Border Grid.Column="5" Background="#607D8B" CornerRadius="0,4,4,0"/>
                                    </Grid>

                                    <!-- Legend -->
                                    <Grid>
                                        <Grid.ColumnDefinitions>
                                            <ColumnDefinition Width="*"/>
                                            <ColumnDefinition Width="*"/>
                                            <ColumnDefinition Width="*"/>
                                        </Grid.ColumnDefinitions>
                                        <Grid.RowDefinitions>
                                            <RowDefinition/>
                                            <RowDefinition/>
                                        </Grid.RowDefinitions>

                                        <StackPanel Grid.Row="0" Grid.Column="0" Orientation="Horizontal" Margin="0,0,8,4">
                                            <Border Width="12" Height="12" Background="#4CAF50" CornerRadius="2" Margin="0,0,6,0"/>
                                            <TextBlock Style="{StaticResource SmallText}" Opacity="0.8">
                                                <Run Text="📁 Folders:"/>
                                                <Run Text="{Binding FoldersCount}" FontWeight="SemiBold"/>
                                            </TextBlock>
                                        </StackPanel>

                                        <StackPanel Grid.Row="0" Grid.Column="1" Orientation="Horizontal" Margin="0,0,8,4">
                                            <Border Width="12" Height="12" Background="#2196F3" CornerRadius="2" Margin="0,0,6,0"/>
                                            <TextBlock Style="{StaticResource SmallText}" Opacity="0.8">
                                                <Run Text="📄 Docs:"/>
                                                <Run Text="{Binding DocumentsCount}" FontWeight="SemiBold"/>
                                            </TextBlock>
                                        </StackPanel>

                                        <StackPanel Grid.Row="0" Grid.Column="2" Orientation="Horizontal" Margin="0,0,8,4">
                                            <Border Width="12" Height="12" Background="#FF9800" CornerRadius="2" Margin="0,0,6,0"/>
                                            <TextBlock Style="{StaticResource SmallText}" Opacity="0.8">
                                                <Run Text="🖼️ Images:"/>
                                                <Run Text="{Binding ImagesCount}" FontWeight="SemiBold"/>
                                            </TextBlock>
                                        </StackPanel>

                                        <StackPanel Grid.Row="1" Grid.Column="0" Orientation="Horizontal" Margin="0,0,8,0">
                                            <Border Width="12" Height="12" Background="#9C27B0" CornerRadius="2" Margin="0,0,6,0"/>
                                            <TextBlock Style="{StaticResource SmallText}" Opacity="0.8">
                                                <Run Text="🔗 Shortcuts:"/>
                                                <Run Text="{Binding ShortcutsCount}" FontWeight="SemiBold"/>
                                            </TextBlock>
                                        </StackPanel>

                                        <StackPanel Grid.Row="1" Grid.Column="1" Orientation="Horizontal" Margin="0,0,8,0">
                                            <Border Width="12" Height="12" Background="#F44336" CornerRadius="2" Margin="0,0,6,0"/>
                                            <TextBlock Style="{StaticResource SmallText}" Opacity="0.8">
                                                <Run Text="⚙️ Apps:"/>
                                                <Run Text="{Binding ExecutablesCount}" FontWeight="SemiBold"/>
                                            </TextBlock>
                                        </StackPanel>

                                        <StackPanel Grid.Row="1" Grid.Column="2" Orientation="Horizontal" Margin="0,0,8,0">
                                            <Border Width="12" Height="12" Background="#607D8B" CornerRadius="2" Margin="0,0,6,0"/>
                                            <TextBlock Style="{StaticResource SmallText}" Opacity="0.8">
                                                <Run Text="📦 Other:"/>
                                                <Run Text="{Binding OtherItemsCount}" FontWeight="SemiBold"/>
                                            </TextBlock>
                                        </StackPanel>
                                    </Grid>
                                </StackPanel>
                            </Border>

                            <!-- Delete Selected Button -->
                            <Button Content="🗑️ Delete Selected Items"
                                    Command="{Binding DeleteSelectedCommand}"
                                    Style="{StaticResource IconButton}"
                                    Background="#F44336"
                                    Padding="16,8" Margin="0,0,0,12"
                                    FontWeight="SemiBold"/>

                            <!-- Scrollable Categories Container -->
                            <ScrollViewer MaxHeight="600" VerticalScrollBarVisibility="Auto">
                                <StackPanel>

                                    <!-- FOLDERS CATEGORY -->
                                    <Border Background="{StaticResource TertiaryBrush}" CornerRadius="8" Padding="12" Margin="0,0,0,8"
                                            Visibility="{Binding FoldersCount, Converter={StaticResource CountToVisibilityConverter}}">
                                        <StackPanel>
                                            <Grid Margin="0,0,0,8">
                                                <Grid.ColumnDefinitions>
                                                    <ColumnDefinition Width="Auto"/>
                                                    <ColumnDefinition Width="*"/>
                                                    <ColumnDefinition Width="Auto"/>
                                                </Grid.ColumnDefinitions>

                                                <CheckBox Grid.Column="0" Content="📁 Folders" FontWeight="SemiBold" FontSize="14"
                                                         Command="{Binding SelectAllFoldersCommand}" Margin="0,0,12,0"/>
                                                <TextBlock Grid.Column="2" Style="{StaticResource SmallText}" Opacity="0.7">
                                                    <Run Text="{Binding FoldersCount}"/> items • <Run Text="{Binding FoldersSizeFormatted}"/>
                                                </TextBlock>
                                            </Grid>

                                            <ItemsControl ItemsSource="{Binding Folders}">
                                                <ItemsControl.ItemTemplate>
                                                    <DataTemplate>
                                                        <Border Background="{StaticResource SecondaryBrush}" CornerRadius="6" Padding="8" Margin="0,0,0,4">
                                                            <Grid>
                                                                <Grid.ColumnDefinitions>
                                                                    <ColumnDefinition Width="Auto"/>
                                                                    <ColumnDefinition Width="Auto"/>
                                                                    <ColumnDefinition Width="*"/>
                                                                    <ColumnDefinition Width="Auto"/>
                                                                    <ColumnDefinition Width="Auto"/>
                                                                </Grid.ColumnDefinitions>

                                                                <CheckBox Grid.Column="0" IsChecked="{Binding IsSelected}" VerticalAlignment="Center" Margin="0,0,8,0"/>
                                                                <TextBlock Grid.Column="1" Text="📁" FontSize="16" Margin="0,0,8,0"/>
                                                                <TextBlock Grid.Column="2" Text="{Binding Name}" Style="{StaticResource BodyText}" VerticalAlignment="Center"/>
                                                                <TextBlock Grid.Column="3" Text="{Binding SizeFormatted}" Style="{StaticResource SmallText}" Opacity="0.7" Margin="8,0"/>

                                                                <StackPanel Grid.Column="4" Orientation="Horizontal">
                                                                    <Button Content="👁️" ToolTip="Preview" Style="{StaticResource IconButton}"
                                                                           Command="{Binding DataContext.PreviewItemCommand, RelativeSource={RelativeSource AncestorType=Page}}"
                                                                           CommandParameter="{Binding}" Padding="6,3" Margin="0,0,4,0" FontSize="12"/>
                                                                    <Button Content="🗑️" ToolTip="Delete" Style="{StaticResource IconButton}"
                                                                           Command="{Binding DataContext.DeleteItemCommand, RelativeSource={RelativeSource AncestorType=Page}}"
                                                                           CommandParameter="{Binding}" Padding="6,3" FontSize="12"/>
                                                                </StackPanel>
                                                            </Grid>
                                                        </Border>
                                                    </DataTemplate>
                                                </ItemsControl.ItemTemplate>
                                            </ItemsControl>
                                        </StackPanel>
                                    </Border>

                                    <!-- DOCUMENTS CATEGORY -->
                                    <Border Background="{StaticResource TertiaryBrush}" CornerRadius="8" Padding="12" Margin="0,0,0,8"
                                            Visibility="{Binding DocumentsCount, Converter={StaticResource CountToVisibilityConverter}}">
                                        <StackPanel>
                                            <Grid Margin="0,0,0,8">
                                                <Grid.ColumnDefinitions>
                                                    <ColumnDefinition Width="Auto"/>
                                                    <ColumnDefinition Width="*"/>
                                                    <ColumnDefinition Width="Auto"/>
                                                </Grid.ColumnDefinitions>

                                                <CheckBox Grid.Column="0" Content="📄 Documents" FontWeight="SemiBold" FontSize="14"
                                                         Command="{Binding SelectAllDocumentsCommand}" Margin="0,0,12,0"/>
                                                <TextBlock Grid.Column="2" Style="{StaticResource SmallText}" Opacity="0.7">
                                                    <Run Text="{Binding DocumentsCount}"/> items • <Run Text="{Binding DocumentsSizeFormatted}"/>
                                                </TextBlock>
                                            </Grid>

                                            <ItemsControl ItemsSource="{Binding Documents}">
                                                <ItemsControl.ItemTemplate>
                                                    <DataTemplate>
                                                        <Border Background="{StaticResource SecondaryBrush}" CornerRadius="6" Padding="8" Margin="0,0,0,4">
                                                            <Grid>
                                                                <Grid.ColumnDefinitions>
                                                                    <ColumnDefinition Width="Auto"/>
                                                                    <ColumnDefinition Width="Auto"/>
                                                                    <ColumnDefinition Width="*"/>
                                                                    <ColumnDefinition Width="Auto"/>
                                                                    <ColumnDefinition Width="Auto"/>
                                                                </Grid.ColumnDefinitions>

                                                                <CheckBox Grid.Column="0" IsChecked="{Binding IsSelected}" VerticalAlignment="Center" Margin="0,0,8,0"/>
                                                                <TextBlock Grid.Column="1" Text="📄" FontSize="16" Margin="0,0,8,0"/>
                                                                <TextBlock Grid.Column="2" Text="{Binding Name}" Style="{StaticResource BodyText}" VerticalAlignment="Center"/>
                                                                <TextBlock Grid.Column="3" Text="{Binding SizeFormatted}" Style="{StaticResource SmallText}" Opacity="0.7" Margin="8,0"/>

                                                                <Button Grid.Column="4" Content="🗑️" ToolTip="Delete" Style="{StaticResource IconButton}"
                                                                       Command="{Binding DataContext.DeleteItemCommand, RelativeSource={RelativeSource AncestorType=Page}}"
                                                                       CommandParameter="{Binding}" Padding="6,3" FontSize="12"/>
                                                            </Grid>
                                                        </Border>
                                                    </DataTemplate>
                                                </ItemsControl.ItemTemplate>
                                            </ItemsControl>
                                        </StackPanel>
                                    </Border>

                                    <!-- IMAGES CATEGORY -->
                                    <Border Background="{StaticResource TertiaryBrush}" CornerRadius="8" Padding="12" Margin="0,0,0,8"
                                            Visibility="{Binding ImagesCount, Converter={StaticResource CountToVisibilityConverter}}">
                                        <StackPanel>
                                            <Grid Margin="0,0,0,8">
                                                <Grid.ColumnDefinitions>
                                                    <ColumnDefinition Width="Auto"/>
                                                    <ColumnDefinition Width="*"/>
                                                    <ColumnDefinition Width="Auto"/>
                                                </Grid.ColumnDefinitions>

                                                <CheckBox Grid.Column="0" Content="🖼️ Images" FontWeight="SemiBold" FontSize="14"
                                                         Command="{Binding SelectAllImagesCommand}" Margin="0,0,12,0"/>
                                                <TextBlock Grid.Column="2" Style="{StaticResource SmallText}" Opacity="0.7">
                                                    <Run Text="{Binding ImagesCount}"/> items • <Run Text="{Binding ImagesSizeFormatted}"/>
                                                </TextBlock>
                                            </Grid>

                                            <ItemsControl ItemsSource="{Binding Images}">
                                                <ItemsControl.ItemTemplate>
                                                    <DataTemplate>
                                                        <Border Background="{StaticResource SecondaryBrush}" CornerRadius="6" Padding="8" Margin="0,0,0,4">
                                                            <Grid>
                                                                <Grid.ColumnDefinitions>
                                                                    <ColumnDefinition Width="Auto"/>
                                                                    <ColumnDefinition Width="Auto"/>
                                                                    <ColumnDefinition Width="*"/>
                                                                    <ColumnDefinition Width="Auto"/>
                                                                    <ColumnDefinition Width="Auto"/>
                                                                </Grid.ColumnDefinitions>

                                                                <CheckBox Grid.Column="0" IsChecked="{Binding IsSelected}" VerticalAlignment="Center" Margin="0,0,8,0"/>
                                                                <TextBlock Grid.Column="1" Text="🖼️" FontSize="16" Margin="0,0,8,0"/>
                                                                <TextBlock Grid.Column="2" Text="{Binding Name}" Style="{StaticResource BodyText}" VerticalAlignment="Center"/>
                                                                <TextBlock Grid.Column="3" Text="{Binding SizeFormatted}" Style="{StaticResource SmallText}" Opacity="0.7" Margin="8,0"/>

                                                                <Button Grid.Column="4" Content="🗑️" ToolTip="Delete" Style="{StaticResource IconButton}"
                                                                       Command="{Binding DataContext.DeleteItemCommand, RelativeSource={RelativeSource AncestorType=Page}}"
                                                                       CommandParameter="{Binding}" Padding="6,3" FontSize="12"/>
                                                            </Grid>
                                                        </Border>
                                                    </DataTemplate>
                                                </ItemsControl.ItemTemplate>
                                            </ItemsControl>
                                        </StackPanel>
                                    </Border>

                                    <!-- SHORTCUTS CATEGORY -->
                                    <Border Background="{StaticResource TertiaryBrush}" CornerRadius="8" Padding="12" Margin="0,0,0,8"
                                            Visibility="{Binding ShortcutsCount, Converter={StaticResource CountToVisibilityConverter}}">
                                        <StackPanel>
                                            <Grid Margin="0,0,0,8">
                                                <Grid.ColumnDefinitions>
                                                    <ColumnDefinition Width="Auto"/>
                                                    <ColumnDefinition Width="*"/>
                                                    <ColumnDefinition Width="Auto"/>
                                                </Grid.ColumnDefinitions>

                                                <CheckBox Grid.Column="0" Content="🔗 Shortcuts" FontWeight="SemiBold" FontSize="14"
                                                         Command="{Binding SelectAllShortcutsCommand}" Margin="0,0,12,0"/>
                                                <TextBlock Grid.Column="2" Style="{StaticResource SmallText}" Opacity="0.7">
                                                    <Run Text="{Binding ShortcutsCount}"/> items • <Run Text="{Binding ShortcutsSizeFormatted}"/>
                                                </TextBlock>
                                            </Grid>

                                            <ItemsControl ItemsSource="{Binding Shortcuts}">
                                                <ItemsControl.ItemTemplate>
                                                    <DataTemplate>
                                                        <Border Background="{StaticResource SecondaryBrush}" CornerRadius="6" Padding="8" Margin="0,0,0,4">
                                                            <Grid>
                                                                <Grid.ColumnDefinitions>
                                                                    <ColumnDefinition Width="Auto"/>
                                                                    <ColumnDefinition Width="Auto"/>
                                                                    <ColumnDefinition Width="*"/>
                                                                    <ColumnDefinition Width="Auto"/>
                                                                    <ColumnDefinition Width="Auto"/>
                                                                </Grid.ColumnDefinitions>

                                                                <CheckBox Grid.Column="0" IsChecked="{Binding IsSelected}" VerticalAlignment="Center" Margin="0,0,8,0"/>
                                                                <TextBlock Grid.Column="1" Text="🔗" FontSize="16" Margin="0,0,8,0"/>
                                                                <TextBlock Grid.Column="2" Text="{Binding Name}" Style="{StaticResource BodyText}" VerticalAlignment="Center"/>
                                                                <TextBlock Grid.Column="3" Text="{Binding SizeFormatted}" Style="{StaticResource SmallText}" Opacity="0.7" Margin="8,0"/>

                                                                <Button Grid.Column="4" Content="🗑️" ToolTip="Delete" Style="{StaticResource IconButton}"
                                                                       Command="{Binding DataContext.DeleteItemCommand, RelativeSource={RelativeSource AncestorType=Page}}"
                                                                       CommandParameter="{Binding}" Padding="6,3" FontSize="12"/>
                                                            </Grid>
                                                        </Border>
                                                    </DataTemplate>
                                                </ItemsControl.ItemTemplate>
                                            </ItemsControl>
                                        </StackPanel>
                                    </Border>

                                    <!-- EXECUTABLES CATEGORY -->
                                    <Border Background="{StaticResource TertiaryBrush}" CornerRadius="8" Padding="12" Margin="0,0,0,8"
                                            Visibility="{Binding ExecutablesCount, Converter={StaticResource CountToVisibilityConverter}}">
                                        <StackPanel>
                                            <Grid Margin="0,0,0,8">
                                                <Grid.ColumnDefinitions>
                                                    <ColumnDefinition Width="Auto"/>
                                                    <ColumnDefinition Width="*"/>
                                                    <ColumnDefinition Width="Auto"/>
                                                </Grid.ColumnDefinitions>

                                                <CheckBox Grid.Column="0" Content="⚙️ Applications" FontWeight="SemiBold" FontSize="14"
                                                         Command="{Binding SelectAllExecutablesCommand}" Margin="0,0,12,0"/>
                                                <TextBlock Grid.Column="2" Style="{StaticResource SmallText}" Opacity="0.7">
                                                    <Run Text="{Binding ExecutablesCount}"/> items • <Run Text="{Binding ExecutablesSizeFormatted}"/>
                                                </TextBlock>
                                            </Grid>

                                            <ItemsControl ItemsSource="{Binding Executables}">
                                                <ItemsControl.ItemTemplate>
                                                    <DataTemplate>
                                                        <Border Background="{StaticResource SecondaryBrush}" CornerRadius="6" Padding="8" Margin="0,0,0,4">
                                                            <Grid>
                                                                <Grid.ColumnDefinitions>
                                                                    <ColumnDefinition Width="Auto"/>
                                                                    <ColumnDefinition Width="Auto"/>
                                                                    <ColumnDefinition Width="*"/>
                                                                    <ColumnDefinition Width="Auto"/>
                                                                    <ColumnDefinition Width="Auto"/>
                                                                </Grid.ColumnDefinitions>

                                                                <CheckBox Grid.Column="0" IsChecked="{Binding IsSelected}" VerticalAlignment="Center" Margin="0,0,8,0"/>
                                                                <TextBlock Grid.Column="1" Text="⚙️" FontSize="16" Margin="0,0,8,0"/>
                                                                <TextBlock Grid.Column="2" Text="{Binding Name}" Style="{StaticResource BodyText}" VerticalAlignment="Center"/>
                                                                <TextBlock Grid.Column="3" Text="{Binding SizeFormatted}" Style="{StaticResource SmallText}" Opacity="0.7" Margin="8,0"/>

                                                                <Button Grid.Column="4" Content="🗑️" ToolTip="Delete" Style="{StaticResource IconButton}"
                                                                       Command="{Binding DataContext.DeleteItemCommand, RelativeSource={RelativeSource AncestorType=Page}}"
                                                                       CommandParameter="{Binding}" Padding="6,3" FontSize="12"/>
                                                            </Grid>
                                                        </Border>
                                                    </DataTemplate>
                                                </ItemsControl.ItemTemplate>
                                            </ItemsControl>
                                        </StackPanel>
                                    </Border>

                                    <!-- OTHER CATEGORY -->
                                    <Border Background="{StaticResource TertiaryBrush}" CornerRadius="8" Padding="12" Margin="0,0,0,8"
                                            Visibility="{Binding OtherItemsCount, Converter={StaticResource CountToVisibilityConverter}}">
                                        <StackPanel>
                                            <Grid Margin="0,0,0,8">
                                                <Grid.ColumnDefinitions>
                                                    <ColumnDefinition Width="Auto"/>
                                                    <ColumnDefinition Width="*"/>
                                                    <ColumnDefinition Width="Auto"/>
                                                </Grid.ColumnDefinitions>

                                                <CheckBox Grid.Column="0" Content="📦 Other Files" FontWeight="SemiBold" FontSize="14"
                                                         Command="{Binding SelectAllOtherCommand}" Margin="0,0,12,0"/>
                                                <TextBlock Grid.Column="2" Style="{StaticResource SmallText}" Opacity="0.7">
                                                    <Run Text="{Binding OtherItemsCount}"/> items • <Run Text="{Binding OtherItemsSizeFormatted}"/>
                                                </TextBlock>
                                            </Grid>

                                            <ItemsControl ItemsSource="{Binding OtherItems}">
                                                <ItemsControl.ItemTemplate>
                                                    <DataTemplate>
                                                        <Border Background="{StaticResource SecondaryBrush}" CornerRadius="6" Padding="8" Margin="0,0,0,4">
                                                            <Grid>
                                                                <Grid.ColumnDefinitions>
                                                                    <ColumnDefinition Width="Auto"/>
                                                                    <ColumnDefinition Width="Auto"/>
                                                                    <ColumnDefinition Width="*"/>
                                                                    <ColumnDefinition Width="Auto"/>
                                                                    <ColumnDefinition Width="Auto"/>
                                                                </Grid.ColumnDefinitions>

                                                                <CheckBox Grid.Column="0" IsChecked="{Binding IsSelected}" VerticalAlignment="Center" Margin="0,0,8,0"/>
                                                                <TextBlock Grid.Column="1" Text="📦" FontSize="16" Margin="0,0,8,0"/>
                                                                <TextBlock Grid.Column="2" Text="{Binding Name}" Style="{StaticResource BodyText}" VerticalAlignment="Center"/>
                                                                <TextBlock Grid.Column="3" Text="{Binding SizeFormatted}" Style="{StaticResource SmallText}" Opacity="0.7" Margin="8,0"/>

                                                                <Button Grid.Column="4" Content="🗑️" ToolTip="Delete" Style="{StaticResource IconButton}"
                                                                       Command="{Binding DataContext.DeleteItemCommand, RelativeSource={RelativeSource AncestorType=Page}}"
                                                                       CommandParameter="{Binding}" Padding="6,3" FontSize="12"/>
                                                            </Grid>
                                                        </Border>
                                                    </DataTemplate>
                                                </ItemsControl.ItemTemplate>
                                            </ItemsControl>
                                        </StackPanel>
                                    </Border>

                                </StackPanel>
                            </ScrollViewer>

                            <TextBlock Text="💡 Tip: Click category checkboxes to select/deselect all items in that category"
                                     Style="{StaticResource SmallText}" Opacity="0.7" Margin="0,12,0,0"/>
                        </StackPanel>
                    </StackPanel>
                </Border>


'@

# Combine the parts
$newContent = $before + $newSection + $after

# Write back to file
Set-Content $file $newContent -NoNewline
Write-Host "Desktop Items UI updated successfully!"
