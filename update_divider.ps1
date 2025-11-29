$file = 'C:\Users\thebr\OneDrive\Desktop\OMNIA\OMNIA\Views\MainWindow.xaml'
$content = Get-Content $file -Raw

$old = @'
                        <!-- Separator -->
                        <Border Height="1" Background="{StaticResource TertiaryBrush}"
                                Margin="16,20" />
'@

$new = @'
                        <!-- Separator with Glowing Animation -->
                        <Border Height="2" Margin="16,20" CornerRadius="1">
                            <Border.Background>
                                <LinearGradientBrush StartPoint="0,0" EndPoint="1,0">
                                    <GradientStop Color="#8A2BE2" Offset="0"/>
                                    <GradientStop Color="#00D4FF" Offset="0.5"/>
                                    <GradientStop Color="#8A2BE2" Offset="1"/>
                                </LinearGradientBrush>
                            </Border.Background>
                            <Border.Effect>
                                <DropShadowEffect Color="#00D4FF" BlurRadius="8"
                                                ShadowDepth="0" Opacity="0.6"/>
                            </Border.Effect>
                            <Border.Triggers>
                                <EventTrigger RoutedEvent="Border.Loaded">
                                    <BeginStoryboard>
                                        <Storyboard RepeatBehavior="Forever">
                                            <DoubleAnimation Storyboard.TargetProperty="(Border.Effect).(DropShadowEffect.BlurRadius)"
                                                           From="8" To="15" Duration="0:0:1.5"
                                                           AutoReverse="True"/>
                                            <DoubleAnimation Storyboard.TargetProperty="(Border.Effect).(DropShadowEffect.Opacity)"
                                                           From="0.6" To="0.9" Duration="0:0:1.5"
                                                           AutoReverse="True"/>
                                        </Storyboard>
                                    </BeginStoryboard>
                                </EventTrigger>
                            </Border.Triggers>
                        </Border>
'@

$content = $content -replace [regex]::Escape($old), $new
Set-Content $file $content -NoNewline
Write-Host "Divider updated successfully!"
